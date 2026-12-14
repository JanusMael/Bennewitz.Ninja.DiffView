using DiffPlex;

namespace Fixture;

/// <summary>What the fixture's set is judged by: which version of DiffPlex the build took.</summary>
public sealed class VersionTests
{
    /// <summary>The version <c>Directory.Packages.props</c> pins, as DiffPlex's assembly reports it.</summary>
    private static readonly Version Pinned = new(1, 9, 0, 0);

    [Fact]
    public void The_assembly_loaded_is_the_version_the_fixture_pins()
    {
        Version? loaded = typeof(Differ).Assembly.GetName().Version;
        Assert.True(loaded == Pinned, $"DiffPlex {loaded} is loaded, where the fixture pins {Pinned}.");
    }

    // Holds nothing of its own: it fails under the set's second mutation, in words that carry the version the build
    // compiled against, which is the pinned one only if the build restored after the first mutation's revert.
    [Fact]
    public void A_failure_here_says_which_version_the_build_compiled_against()
    {
        Version? compiled = typeof(VersionTests).Assembly.GetReferencedAssemblies()
            .Single(reference => reference.Name == "DiffPlex")
            .Version;
        Assert.True(compiled is not null, $"The build compiled against DiffPlex {compiled}.");
    }
}
