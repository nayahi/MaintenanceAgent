using Xunit;

namespace SoftwareFactory.Tests;

public class DesignTests
{
    private static readonly string[] Block = ["var a = Load();", "if (a is null) return;", "a.Trim();", "a.Sort();", "a.Save();", "Log(a);"];

    private static IReadOnlyList<string> Find(string[] added, params (string File, string[] Lines)[] others)
    {
        var files = others.ToDictionary(o => o.File, o => o.Lines);
        files["new.cs"] = added;
        return Duplicates.Find(added.Select((t, i) => new PatchLine("new.cs", i + 1, t)), files, 6);
    }

    [Fact]
    public void Copied_code_is_found_whatever_its_layout()
    {
        string[] copy = ["{", .. Block.Select(l => "        " + l), "// a remark", "}"];
        Assert.Equal("new.cs:2 repeats old.cs:1", Assert.Single(Find(copy, ("old.cs", Block))));
    }

    [Fact]
    public void Five_equal_lines_are_not_enough() => Assert.Empty(Find(Block[..5], ("old.cs", Block)));

    [Fact]
    public void Code_pasted_twice_within_one_change_is_found_once() => Assert.Single(Find([.. Block, "Other();", .. Block]));

    [Fact]
    public void A_run_of_equal_lines_is_not_its_own_copy() => Assert.Empty(Find(Enumerable.Repeat("Add(1);", 9).ToArray()));

    [Fact]
    public void Braces_imports_and_comments_do_not_count()
    {
        string[] noise = ["using System;", "using System.IO;", "namespace X;", "{", "}", "// a", "// b", "{", "}"];
        Assert.Empty(Find(noise, ("old.cs", noise)));
    }

    [Fact]
    public void Old_copies_are_left_alone() =>
        Assert.Empty(Duplicates.Find([], new Dictionary<string, string[]> { ["a.cs"] = Block, ["b.cs"] = Block }, 6));

    [Fact]
    public void Line_numbers_of_a_patch_are_those_of_the_file()
    {
        var diff = new Diff("diff --git a/x.cs b/x.cs\n--- a/x.cs\n+++ b/x.cs\n@@ -10,3 +20,3 @@ void M()\n same\n-old\n+new\n same\n", ["x.cs"], [], 2);
        Assert.Equal(new PatchLine("x.cs", 21, "new"), Assert.Single(diff.Lines('+')));
        Assert.Equal(new PatchLine("x.cs", 11, "old"), Assert.Single(diff.Lines('-')));
    }

    [Fact]
    public async Task A_builder_that_pastes_code_is_sent_back_and_the_design_reaches_the_report()
    {
        using var shop = await Workshop.OpenAsync();
        Directory.CreateDirectory(Path.Combine(shop.Root, "MaintenanceAgent"));
        File.WriteAllLines(Path.Combine(shop.Root, "MaintenanceAgent", "Old.cs"), Block);
        await shop.Git.CommitAsync("old");
        shop.Agent.On("build", r =>
        {
            var file = Path.Combine(r.Directory, "MaintenanceAgent", "New.cs");
            if (File.Exists(file)) File.WriteAllText(file, "Shared();\n"); else File.WriteAllLines(file, Block);
            return new BuildReport("done", [], []);
        });

        var result = await shop.RunAsync();

        Assert.Equal((Outcome.Done, 1), (result.Outcome, result.Record.Failures));
        Assert.Contains("MaintenanceAgent/New.cs:1 repeats MaintenanceAgent/Old.cs:1", shop.Agent.Calls.Last(c => c.Role == "build").Prompt);
        Assert.Contains("| One place greets | none |", Ledger.Report(result.Record));
    }

    [Fact]
    public async Task Each_role_works_with_the_skills_the_policy_gives_it()
    {
        using var shop = await Workshop.OpenAsync();
        await shop.RunAsync();

        foreach (var call in shop.Agent.Calls)
            Assert.All(shop.Policy.Roles[call.Role].Skills, s => Assert.Contains($"<skill name=\"{s}\">", call.Prompt));
        Assert.DoesNotContain(shop.Agent.Calls, c => c.Prompt.Contains("description: "));
    }

    [Fact]
    public void Every_skill_the_policy_names_exists_and_a_role_without_one_is_refused()
    {
        var file = Path.Combine(Workshop.FactoryHome, "policy.json");
        foreach (var skill in Policy.Load(file).Roles.Values.SelectMany(r => r.Skills)) Assert.NotEmpty(Workshop.Prompts.Skill(skill));
        Assert.Throws<InvalidDataException>(() => Workshop.Prompts.Skill("no-such-skill"));

        var broken = Path.GetTempFileName();
        File.WriteAllText(broken, File.ReadAllText(file).Replace("\"skills\": [\"write-docs\"]", "\"skills\": []"));
        Assert.Contains("docs", Assert.Throws<InvalidDataException>(() => Policy.Load(broken)).Message);
        File.Delete(broken);
    }

    [Fact]
    public async Task A_risk_set_at_intake_can_be_raised_but_not_lowered()
    {
        using var shop = await Workshop.OpenAsync();
        var result = await shop.RunAsync(Workshop.Item with { AtLeast = Risk.High });

        Assert.Equal("high", result.Record.Risk);
        Assert.Contains(shop.Agent.Calls, c => c.Role == "review2");
    }
}
