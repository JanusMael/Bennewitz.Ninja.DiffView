using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// What the repository takes from the family's conventions, plan 00042: CI packs on every push and checks what it
/// packed, the release builds once under one stamp, the macOS job of a CI run GitHub found no machine for is run again,
/// the <c>theme-audit</c> tool is the version of the library the tests read, and a build leaves the native libraries'
/// debug symbols in the NuGet cache but for the ones the demo's Debug build keeps to debug into.
/// </summary>
/// <remarks>
/// The workflows are read as text with their comments left out, as <see cref="SuiteCountTests"/> does, so what a
/// workflow does when it runs is GitHub's to show. The rerun workflow above all runs from <c>main</c>'s copy alone and
/// acts only when GitHub drops a job, so what is held here is that the names it reads are ones CI gives, and the two
/// clauses that keep it from running a real failure again.
/// </remarks>
public sealed partial class FamilyConventionTests
{
    private const string ThemeAuditTool = "bennewitz.ninja.xamlquality.themeaudit";

    private const string ThemeAuditLibrary = "Bennewitz.Ninja.XamlQuality";

    private const string PackJob = "pack";

    /// <summary>The form AutoVersioning's README gives: the building machine's local time, whose zone the generator records.</summary>
    private const string Stamp = "-p:BuildTimestamp=$(date +%Y%m%d%H%M%S)";

    private const string Rerun = "rerun-dropped-macos.yml";

    /// <summary>The native library whose assets the symbols reading must find, so that a reading of none cannot pass.</summary>
    private const string NativeLibrary = "libSkiaSharp";

    private const string Demo = "src/DiffView.Demo/DiffView.Demo.csproj";

    /// <summary>The platform the SDK is said to run on when the build is asked what it keeps.</summary>
    private const string SdkPlatform = "win-x64";

    /// <summary>What a Debug build of the demo keeps, for <see cref="SdkPlatform"/>.</summary>
    private const string DemoKeeps = "runtimes/win-x64/native/libSkiaSharp.pdb";

    /// <summary>The two lists the SDK resolves native files into: with no runtime identifier, and with one.</summary>
    private static readonly string[] CopyLocalItems = ["RuntimeTargetsCopyLocalItems", "NativeCopyLocalItems"];

    [Fact]
    public void The_ci_workflow_packs_the_solution_and_checks_what_it_packed()
    {
        string job = string.Join('\n', JobsOf(Workflow("ci.yml")).GetValueOrDefault(PackJob, []));
        Assert.True(
            job.Length > 0,
            $"ci.yml has no job '{PackJob}', so a packaging mistake is found by the release, with its tag already pushed.");

        Match pack = Pack().Match(job);
        Assert.True(
            pack.Success,
            $"ci.yml's job '{PackJob}' does not pack the solution into a directory it names: 'dotnet pack DiffView.slnx … --output <directory>'.");

        Match check = AssertPackages().Match(job, pack.Index);
        Assert.True(
            check.Success,
            $"ci.yml's job '{PackJob}' packs and then runs no 'dotnet run scripts/assert-packages.cs -- <directory>', so what it packed is checked by nothing.");

        string packed = pack.Groups["directory"].Value;
        string checkedIn = check.Groups["directory"].Value;
        Assert.True(
            checkedIn == packed,
            $"ci.yml's job '{PackJob}' packs into {packed} and checks {checkedIn}, so what it checks is not what it packed.");
    }

    [Fact]
    public void The_release_builds_once_under_one_stamp_and_every_step_after_it_reuses_that_build()
    {
        string[] steps = StepsOf(Workflow("release.yml"));

        string[] builds = [.. steps.Where(step => Build().IsMatch(step))];
        Assert.True(
            builds.Length == 1,
            $"release.yml builds the solution in {builds.Length} steps, where it builds it once and tests and packs that build.");
        Assert.True(
            builds[0].Contains(Stamp, StringComparison.Ordinal),
            $"release.yml's build is given no '{Stamp}': each project then takes the time as it is evaluated, and one release "
                + "can carry assemblies stamped a minute apart. The stamp is local time, which AutoVersioning reads and records "
                + "the zone of, so it is not given as UTC.");

        string[] after = [.. steps.Where(step => Reuse().IsMatch(step))];
        Assert.True(after.Length > 0, "This reading finds no step of release.yml that tests or packs, so it holds nothing to the build's stamp.");
        foreach (string step in after)
        {
            Assert.True(
                step.Contains("--no-build", StringComparison.Ordinal),
                $"release.yml's step '{FirstLine(step)}' builds again, under a stamp of its own.");
        }
    }

    [Fact]
    public void The_macos_rerun_watches_a_workflow_and_a_job_ci_gives()
    {
        string rerun = string.Join('\n', Workflow(Rerun));
        string[] ci = Workflow("ci.yml");

        Match watched = Watched().Match(rerun);
        Assert.True(watched.Success, $"{Rerun} names no workflow it runs after.");
        string[] workflows = Split(watched.Groups["names"].Value);
        string named = ci.Select(line => WorkflowName().Match(line)).FirstOrDefault(match => match.Success)?.Groups["name"].Value ?? "";
        Assert.True(
            workflows.Contains(named, StringComparer.Ordinal),
            $"{Rerun} runs after {string.Join(", ", workflows.Select(name => $"'{name}'"))}, and ci.yml is named '{named}', so it never runs and says nothing.");

        Match looked = WatchedJob().Match(rerun);
        Assert.True(looked.Success, $"{Rerun} compares no job's name, so it has no job to look for.");
        string job = looked.Groups["name"].Value;

        string[] jobs = [.. JobsOf(ci).SelectMany(entry => NamesOf(entry.Key, entry.Value))];
        Assert.True(jobs.Length > 0, "This reading finds no job of ci.yml, so it can find no job the rerun looks for among them.");
        Assert.True(
            jobs.Contains(job, StringComparer.Ordinal),
            $"{Rerun} looks for a job named '{job}', and ci.yml's jobs are named {string.Join(", ", jobs.Select(name => $"'{name}'"))}, "
                + "so it never finds the job it is for and says nothing.");
    }

    [Fact]
    public void The_macos_rerun_runs_again_only_a_first_attempt_and_only_a_job_that_ran_no_step()
    {
        string rerun = string.Join('\n', Workflow(Rerun));

        Assert.True(
            rerun.Contains("github.event.workflow_run.run_attempt == 1", StringComparison.Ordinal),
            $"{Rerun} acts on any attempt, so a job GitHub drops every time is run again without end.");
        Assert.True(
            rerun.Contains("(.steps | length) == 0", StringComparison.Ordinal),
            $"{Rerun} runs again a job that ran a step, so a test that fails now and then is run until it passes.");
    }

    /// <summary>
    /// <c>dotnet theme-audit</c> runs the tool <c>dotnet-tools.json</c> pins, and the tests that hold the report and the
    /// compat dictionaries to a fresh run read the library <c>Directory.Packages.props</c> pins. A release of the tool has
    /// moved the report's digests before, so the two at different versions disagree about what is stale.
    /// </summary>
    [Fact]
    public void The_theme_audit_tool_is_pinned_at_the_version_of_the_library_the_tests_read()
    {
        string manifest = Path.Combine(RepoPaths.Root, "dotnet-tools.json");
        Assert.True(File.Exists(manifest), "There is no dotnet-tools.json, so `dotnet theme-audit` runs no pinned tool.");

        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(manifest));
        JsonElement? tool = null;
        if (document.RootElement.TryGetProperty("tools", out JsonElement tools))
        {
            foreach (JsonProperty entry in tools.EnumerateObject())
            {
                if (string.Equals(entry.Name, ThemeAuditTool, StringComparison.OrdinalIgnoreCase))
                {
                    tool = entry.Value;
                }
            }
        }

        Assert.True(tool is not null, $"dotnet-tools.json pins no {ThemeAuditTool}, so `dotnet theme-audit` finds no tool to run.");

        string[] commands = tool.Value.TryGetProperty("commands", out JsonElement listed)
            ? [.. listed.EnumerateArray().Select(command => command.GetString() ?? "")]
            : [];
        Assert.True(
            commands.Contains("theme-audit", StringComparer.Ordinal),
            $"dotnet-tools.json gives {ThemeAuditTool} no command theme-audit, which the README and theme-audit.json run.");

        string? library = XDocument.Load(Path.Combine(RepoPaths.Root, "Directory.Packages.props"))
            .Descendants("PackageVersion")
            .FirstOrDefault(pin => (string?)pin.Attribute("Include") == ThemeAuditLibrary)?
            .Attribute("Version")?.Value;
        Assert.True(library is not null, $"Directory.Packages.props pins no {ThemeAuditLibrary}, so there is no version to hold the tool to.");

        string? pinned = tool.Value.TryGetProperty("version", out JsonElement version) ? version.GetString() : null;
        Assert.True(
            pinned == library,
            $"dotnet-tools.json pins {ThemeAuditTool} at {pinned}, and the tests read {ThemeAuditLibrary} at {library}: the "
                + "tool would write a report and dictionaries the tests call stale, or pass what they refuse. Move both together.");
    }

    /// <summary>
    /// The root <c>Directory.Build.targets</c> takes the native libraries' <c>.pdb</c> files out of the items a build
    /// copies, which are the items its <c>.deps.json</c> is written from, and a test project names none to keep. So
    /// this reads this test assembly's own <c>.deps.json</c>: what its build was given, on whatever system it ran.
    /// </summary>
    [Fact]
    public void The_native_libraries_debug_symbols_stay_in_the_nuget_cache()
    {
        string deps = Path.ChangeExtension(typeof(FamilyConventionTests).Assembly.Location, ".deps.json");
        Assert.True(File.Exists(deps), $"There is no {deps}, so this reads none of the assets this test assembly's build was given.");

        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(deps));
        string[] assets = [.. NativeAssetsOf(document.RootElement)];
        Assert.True(
            assets.Any(asset => Path.GetFileName(asset).StartsWith(NativeLibrary, StringComparison.Ordinal)),
            $"{Path.GetFileName(deps)} names no native asset of {NativeLibrary}'s, so this reading finds none of the libraries whose symbols it is about.");

        string[] symbols = [.. assets.Where(asset => asset.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase))];
        Assert.True(
            symbols.Length == 0,
            $"{Path.GetFileName(deps)} names {symbols.Length} native .pdb file(s), {string.Join(", ", symbols.Select(Path.GetFileName).Distinct())}: "
                + "a build copies them into every output that takes the library, about 300 MB each, and nothing reads them there. "
                + "Directory.Build.targets' LeaveNativeSymbolsInTheCache takes them out before anything copies.");
    }

    /// <summary>
    /// <c>KeepNativeSymbols</c>, asked of the build itself: a Debug build of the demo keeps SkiaSharp's symbols for the
    /// platform the SDK runs on, to debug into, and a Release build keeps none, Brian's choice of 2026-12-30. The SDK is
    /// said to run on <c>win-x64</c>, the one kind of platform whose packages carry a <c>.pdb</c>, so a runner on any
    /// system asks the same question, as Templates' <c>verify-release</c> does.
    /// </summary>
    [Fact]
    public void A_debug_build_of_the_demo_keeps_skias_symbols_for_its_own_platform_and_a_release_build_none()
    {
        string[] debug = KeptNativeSymbols(Demo, "Debug");
        Assert.True(
            debug.SequenceEqual([DemoKeeps], StringComparer.OrdinalIgnoreCase),
            $"A Debug build of the demo keeps the native symbols [{string.Join(", ", debug)}], where KeepNativeSymbols should keep "
                + $"[{DemoKeeps}]: SkiaSharp's for the platform the SDK runs on, to debug into, and nothing else.");

        string[] release = KeptNativeSymbols(Demo, "Release");
        Assert.True(
            release.Length == 0,
            $"A Release build of the demo keeps the native symbols [{string.Join(", ", release)}], where it should keep none.");
    }

    private static string[] Workflow(string name)
    {
        string path = Path.Combine(RepoPaths.Root, ".github", "workflows", name);
        Assert.True(File.Exists(path), $"There is no workflow {name}.");
        return [.. File.ReadLines(path).Where(line => !line.TrimStart().StartsWith('#'))];
    }

    /// <summary>Each job under <c>jobs:</c>, by its key, with the lines beneath it.</summary>
    private static Dictionary<string, string[]> JobsOf(string[] lines)
    {
        Dictionary<string, string[]> jobs = new(StringComparer.Ordinal);
        string? key = null;
        List<string> body = [];
        foreach (string line in lines.SkipWhile(line => line != "jobs:").Skip(1))
        {
            Match job = JobKey().Match(line);
            if (job.Success)
            {
                if (key is not null)
                {
                    jobs[key] = [.. body];
                }

                key = job.Groups["key"].Value;
                body = [];
            }
            else if (line.Length > 0 && !line.StartsWith(' '))
            {
                break;
            }
            else if (key is not null)
            {
                body.Add(line);
            }
        }

        if (key is not null)
        {
            jobs[key] = [.. body];
        }

        return jobs;
    }

    /// <summary>The names GitHub gives a job's runs: its key where it has no name, and one per value of a matrix its name reads.</summary>
    private static IEnumerable<string> NamesOf(string key, string[] body)
    {
        string? name = body.Select(line => JobName().Match(line)).FirstOrDefault(match => match.Success)?.Groups["name"].Value;
        if (name is null)
        {
            return [key];
        }

        Match axis = MatrixReference().Match(name);
        if (!axis.Success)
        {
            return [name];
        }

        string values = body
            .Select(line => MatrixAxis().Match(line))
            .Where(match => match.Success && match.Groups["axis"].Value == axis.Groups["axis"].Value)
            .Select(match => match.Groups["values"].Value)
            .FirstOrDefault() ?? "";
        return Split(values).Select(value => name.Replace(axis.Value, value, StringComparison.Ordinal));
    }

    private static string[] StepsOf(string[] lines) => Item().Split(string.Join('\n', lines));

    private static string FirstLine(string step) => step.Split('\n')[0].Trim();

    private static string[] Split(string list)
        => list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    /// <summary>
    /// The native <c>.pdb</c> files a build of <paramref name="project"/> in <paramref name="configuration"/> would copy,
    /// by their path in the package, as MSBuild has them once <c>ResolvePackageAssets</c> and the targets after it have
    /// run, with the SDK said to run on <see cref="SdkPlatform"/>. The project must resolve <see cref="NativeLibrary"/>'s
    /// native assets, or a reading of no item at all would find no symbols either.
    /// </summary>
    private static string[] KeptNativeSymbols(string project, string configuration)
    {
        (int code, string output, string error) = ReceivedFileTests.Dotnet(
            [
                "msbuild", RepoPaths.Source(project), "-t:ResolvePackageAssets", .. CopyLocalItems.Select(item => $"-getItem:{item}"),
                $"-p:Configuration={configuration}", $"-p:NETCoreSdkRuntimeIdentifier={SdkPlatform}", "-nodeReuse:false",
            ]);
        Assert.True(code == 0, $"dotnet msbuild could not say which native files {project} takes in {configuration}:\n{output}{error}");

        // An item type with no item, even one the project never defines, still prints as an empty array.
        using JsonDocument evaluation = JsonDocument.Parse(output);
        JsonElement items = evaluation.RootElement.GetProperty("Items");
        string[] assets =
        [
            .. CopyLocalItems
                .SelectMany(type => items.GetProperty(type).EnumerateArray())
                .Select(item => item.TryGetProperty("PathInPackage", out JsonElement path) ? path.GetString() ?? "" : ""),
        ];
        Assert.True(
            assets.Any(asset => Path.GetFileName(asset).StartsWith(NativeLibrary, StringComparison.Ordinal)),
            $"{project} resolves no native asset of {NativeLibrary}'s in {configuration}, so this reading finds none of the libraries whose symbols it is about.");

        return [.. assets.Where(asset => asset.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)).Order(StringComparer.Ordinal)];
    }

    /// <summary>
    /// The native assets a <c>.deps.json</c> names, by path: each library's <c>native</c> entries, and its
    /// <c>runtimeTargets</c> whose asset type is native, which is where a build with no runtime identifier lists them.
    /// </summary>
    private static IEnumerable<string> NativeAssetsOf(JsonElement root)
    {
        if (!root.TryGetProperty("targets", out JsonElement targets))
        {
            yield break;
        }

        foreach (JsonProperty library in targets.EnumerateObject().SelectMany(target => target.Value.EnumerateObject()))
        {
            if (library.Value.TryGetProperty("native", out JsonElement native))
            {
                foreach (JsonProperty asset in native.EnumerateObject())
                {
                    yield return asset.Name;
                }
            }

            if (library.Value.TryGetProperty("runtimeTargets", out JsonElement runtime))
            {
                foreach (JsonProperty asset in runtime.EnumerateObject())
                {
                    if (asset.Value.TryGetProperty("assetType", out JsonElement type) && type.GetString() == "native")
                    {
                        yield return asset.Name;
                    }
                }
            }
        }
    }

    [GeneratedRegex(@"^  (?<key>[\w-]+):\s*$")]
    private static partial Regex JobKey();

    [GeneratedRegex(@"^ {4}name:\s*(?<name>.+?)\s*$")]
    private static partial Regex JobName();

    [GeneratedRegex(@"\$\{\{\s*matrix\.(?<axis>\w+)\s*\}\}")]
    private static partial Regex MatrixReference();

    [GeneratedRegex(@"^\s+(?<axis>\w+):\s*\[(?<values>[^\]]*)\]\s*$")]
    private static partial Regex MatrixAxis();

    [GeneratedRegex(@"^name:\s*(?<name>.+?)\s*$")]
    private static partial Regex WorkflowName();

    [GeneratedRegex(@"^\s*workflows:\s*\[(?<names>[^\]]*)\]", RegexOptions.Multiline)]
    private static partial Regex Watched();

    [GeneratedRegex(@"\.name == ""(?<name>[^""]+)""")]
    private static partial Regex WatchedJob();

    [GeneratedRegex(@"\bdotnet pack DiffView\.slnx\b[^\n]*--output (?<directory>\S+)")]
    private static partial Regex Pack();

    [GeneratedRegex(@"\bdotnet run scripts/assert-packages\.cs -- (?<directory>\S+)")]
    private static partial Regex AssertPackages();

    [GeneratedRegex(@"\bdotnet\s+build\b")]
    private static partial Regex Build();

    [GeneratedRegex(@"\bdotnet\s+(?:test|pack)\b")]
    private static partial Regex Reuse();

    [GeneratedRegex(@"^\s*- ", RegexOptions.Multiline)]
    private static partial Regex Item();
}
