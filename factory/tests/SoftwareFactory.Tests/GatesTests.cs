using Xunit;

namespace SoftwareFactory.Tests;

public class GatesTests
{
    private static readonly Policy Policy = Policy.Load(Path.Combine(Workshop.FactoryHome, "policy.json"));

    private static string[] Failures(string patchBody, string file = "src/a.cs", string[]? deleted = null, int lines = 1) =>
        new Gates(Policy, new FakeDotnet())
            .InspectDiff(new Diff($"diff --git a/{file} b/{file}\n--- a/{file}\n+++ b/{file}\n@@ -1 +1 @@\n{patchBody}", [file], deleted ?? [], lines))
            .Where(r => !r.Passed).Select(r => r.Name).ToArray();

    [Fact]
    public void Ordinary_work_passes() => Assert.Empty(Failures("+var hello = 1;"));

    [Theory]
    [InlineData("factory/prompts/review.md")]
    [InlineData(".github/workflows/ci.yml")]
    [InlineData("MaintenanceAgent/Directory.Build.props")]
    [InlineData("Directory.Build.targets")]
    public void The_factorys_own_rules_are_out_of_reach(string file) => Assert.Contains("frozen paths", Failures("+x", file));

    [Theory]
    [InlineData("+    [Fact(Skip = \"later\")]")]
    [InlineData("+#pragma warning disable CS8602")]
    [InlineData("+    <NoWarn>CS1591</NoWarn>")]
    public void Checks_cannot_be_silenced(string line) => Assert.Contains("checks not silenced", Failures(line));

    [Fact]
    public void Tests_cannot_disappear()
    {
        Assert.Contains("tests kept", Failures("-    [Fact]\n-    public void X() {}"));
        Assert.Contains("tests kept", Failures("", "tests/a.cs", deleted: ["tests/a.cs"]));
        Assert.Empty(Failures("-    [Fact]\n+    [Theory]"));
    }

    [Fact]
    public void Credentials_are_caught_without_being_repeated()
    {
        var key = "ghp_" + new string('a', 36);
        var result = new Gates(Policy, new FakeDotnet()).InspectDiff(new Diff($"diff --git a/a b/a\n@@ -0,0 +1 @@\n+{key}", ["a"], [], 1));

        var secrets = Assert.Single(result, r => !r.Passed);
        Assert.Equal("secrets", secrets.Name);
        Assert.DoesNotContain(key, secrets.Detail);
    }

    [Fact]
    public void A_huge_change_is_refused() => Assert.Contains("size", Failures("+x", lines: 1_000_000));

    [Theory]
    [InlineData("**/Tasks/**", "a/b/Tasks/c/d.cs", true)]
    [InlineData("**/x.cs", "x.cs", true)]
    [InlineData("Scripts/*", "Scripts/sub/x.ps1", false)]
    [InlineData("a.cs", "abcs", false)]
    [InlineData("Scripts/**", @"scripts\x.ps1", true)]
    public void Globs(string pattern, string path, bool expected) => Assert.Equal(expected, Glob.Matches(pattern, path));
}
