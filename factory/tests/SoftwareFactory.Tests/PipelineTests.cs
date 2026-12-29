using Xunit;

namespace SoftwareFactory.Tests;

public class PipelineTests
{
    [Fact]
    public async Task A_clean_run_ends_in_a_commit_with_its_own_record_and_leaves_the_checkout_alone()
    {
        using var shop = await Workshop.OpenAsync();
        var before = await shop.Git.HeadAsync();

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Done, result.Outcome);
        Assert.Equal(before, await shop.Git.HeadAsync());
        Assert.Equal("one\nhello\n", await shop.Git.RunAsync("show", $"{result.Commit}:app.txt"));
        Assert.Contains("\"outcome\": \"done\"", await shop.Git.RunAsync("show", $"{result.Commit}:factory/ledger/demo/run.json"));
        Assert.Single((await shop.Git.RunAsync("worktree", "list")).Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public async Task The_builder_never_sees_the_hidden_scenarios_even_when_one_fails()
    {
        using var shop = await Workshop.OpenAsync();
        var exams = 0;
        shop.Agent.On("verify", _ => new Verification([new("H1", ++exams == 1 ? ScenarioStatus.Fail : ScenarioStatus.Pass, "printed nothing for an empty name")]));

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Done, result.Outcome);
        var builds = shop.Agent.Calls.Where(c => c.Role is "build" or "plan" or "docs").ToList();
        Assert.All(builds, c => Assert.DoesNotContain(Workshop.HiddenText, c.Prompt));
        Assert.Contains("R1: printed nothing for an empty name", builds[^1].Prompt);
    }

    [Fact]
    public async Task Each_rejection_brings_a_stronger_builder_and_then_a_new_plan_before_giving_up()
    {
        using var shop = await Workshop.OpenAsync();
        shop.Processes.GatePasses = _ => false;

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Parked, result.Outcome);
        var limits = shop.Policy.Limits;
        var builds = shop.Agent.Calls.Where(c => c.Role == "build").ToList();
        Assert.Equal(limits.MaxFailures, builds.Count);
        Assert.Equal(shop.Policy.BuilderLadder.Select(r => r.Model), builds.Take(shop.Policy.BuilderLadder.Count).Select(c => c.Config.Model));
        Assert.Equal(2, shop.Agent.Calls.Count(c => c.Role == "plan"));
    }

    [Fact]
    public async Task A_guarded_path_brings_in_the_second_reviewer_whatever_triage_said()
    {
        using var shop = await Workshop.OpenAsync();
        shop.Agent.On("build", r =>
        {
            Directory.CreateDirectory(Path.Combine(r.Directory, "Scripts"));
            File.WriteAllText(Path.Combine(r.Directory, "Scripts", "clean.ps1"), "'hi'");
            return new BuildReport("done", [], []);
        });

        var result = await shop.RunAsync();

        Assert.Equal("high", result.Record.Risk);
        Assert.Contains(shop.Agent.Calls, c => c.Role == "review2");
    }

    [Fact]
    public async Task A_builder_that_edits_the_factory_is_stopped_before_anything_is_built()
    {
        using var shop = await Workshop.OpenAsync();
        var gateRuns = 0;
        shop.Processes.GatePasses = _ => { gateRuns++; return true; };
        shop.Agent.On("build", r =>
        {
            Directory.CreateDirectory(Path.Combine(r.Directory, "factory"));
            File.WriteAllText(Path.Combine(r.Directory, "factory", "policy.json"), "{}");
            return new BuildReport("done", [], []);
        });

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Parked, result.Outcome);
        Assert.Equal(0, gateRuns);
    }

    [Fact]
    public async Task Blocking_review_findings_go_back_to_the_builder_and_a_rebuttal_is_ruled_on()
    {
        using var shop = await Workshop.OpenAsync();
        var reviews = 0;
        shop.Agent.On("review", _ => ++reviews == 1
            ? new Review(ReviewVerdict.Changes, "one problem", [new(Severity.Important, "app.txt", "wrong word", "use hi")])
            : new Review(ReviewVerdict.Approve, "good", []));
        shop.Agent.On("build", r =>
        {
            File.AppendAllText(Path.Combine(r.Directory, "app.txt"), "x\n");
            return new BuildReport("done", r.Prompt.Contains("wrong word") ? [new("wrong word", "the spec says hello")] : [], []);
        });

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Done, result.Outcome);
        Assert.Contains(result.Record.Decisions, d => d.Question.Contains("wrong word"));
        Assert.Contains("because", shop.Agent.Calls.Last(c => c.Role == "review").Prompt);
    }

    [Fact]
    public async Task The_budget_ends_a_run_and_no_call_may_spend_more_than_is_left()
    {
        using var shop = await Workshop.OpenAsync();
        shop.Policy = shop.Policy with { Limits = shop.Policy.Limits with { MaxRunUsd = 1.00m } };
        shop.Agent.CostPerCall = 0.30m;

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Parked, result.Outcome);
        Assert.Contains("budget", result.Detail);
        Assert.All(shop.Agent.Calls.Select((c, i) => (c, i)), x => Assert.True(x.c.BudgetUsd <= 1.00m - 0.30m * x.i));
    }

    [Fact]
    public async Task A_foggy_idea_is_decided_and_split_but_its_children_are_not_split_again()
    {
        using var shop = await Workshop.OpenAsync();
        shop.Agent.On("triage", new Triage(TriageVerdict.Wayfind, "vague", Risk.Low, []))
            .On("wayfind", new WayMap("There", [new("T", new Question("Which way?", ["A", "B"]))], []))
            .On("route", new Route([new("First", "b1"), new("Second", "b2")]));

        var split = await shop.RunAsync();
        var child = await shop.RunAsync(Workshop.Item with { Id = "child", MaySplit = false });

        Assert.Equal(Outcome.Split, split.Outcome);
        Assert.Equal(["First", "Second"], split.Children.Select(c => c.Title));
        Assert.Equal("A", Assert.Single(split.Record.Decisions).Choice);
        Assert.Equal(Outcome.Done, child.Outcome);
    }

    [Theory]
    [InlineData(ScenarioStatus.Unverifiable)]
    [InlineData(ScenarioStatus.Invalid)]
    public async Task An_exam_that_proves_nothing_is_not_a_pass(ScenarioStatus status)
    {
        using var shop = await Workshop.OpenAsync();
        shop.Agent.On("verify", new Verification([new("H1", status, "no shell here")]));

        var result = await shop.RunAsync();

        Assert.Equal(Outcome.Parked, result.Outcome);
        Assert.Contains("0 of 1", result.Detail);
        Assert.Equal(2, shop.Agent.Calls.Count(c => c.Role == "verify"));
        Assert.DoesNotContain(shop.Agent.Calls, c => c.Role == "review");
    }

    [Fact]
    public async Task A_git_hook_left_behind_by_generated_code_never_runs()
    {
        using var shop = await Workshop.OpenAsync();
        var hook = Path.Combine(shop.Root, ".git", "hooks", "pre-commit");
        Directory.CreateDirectory(Path.GetDirectoryName(hook)!);
        File.WriteAllText(hook, "#!/bin/sh\ntouch hook-ran\nexit 1\n");
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        File.WriteAllText(Path.Combine(shop.Root, "app.txt"), "two\n");

        await shop.Git.CommitAsync("second");

        Assert.False(File.Exists(Path.Combine(shop.Root, "hook-ran")));
    }

    [Fact]
    public async Task Merged_code_is_checked_again_when_the_target_moved()
    {
        using var shop = await Workshop.OpenAsync();
        var result = await shop.RunAsync();
        File.WriteAllText(Path.Combine(shop.Root, "other.txt"), "someone else's work\n");
        await shop.Git.CommitAsync("other work");
        var publisher = new Publisher(shop.Policy, shop.Processes, shop.Git);

        shop.Processes.GatePasses = cwd => !File.Exists(Path.Combine(cwd, "other.txt"));
        var problem = await publisher.PrepareAsync(result.Branch!, "HEAD", default);

        Assert.Contains("once merged", problem);
    }
}
