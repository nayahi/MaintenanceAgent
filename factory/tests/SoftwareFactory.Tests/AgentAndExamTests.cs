using System.Xml.Linq;
using Xunit;

namespace SoftwareFactory.Tests;

public class AgentAndExamTests
{
    [Fact]
    public async Task The_model_process_is_locked_down()
    {
        var spy = new Spy("""{"total_cost_usd":0.5,"num_turns":3,"is_error":false,"structured_output":{"a":1}}""");
        var policy = Policy.Load(Path.Combine(Workshop.FactoryHome, "policy.json"));

        var reply = await new ClaudeAgent(spy).RunAsync(new("build", policy.Roles["build"], "the prompt", "{}", ".", 1.5m, TimeSpan.FromMinutes(1)), default);

        Assert.Equal((0.5m, 3), (reply.CostUsd, reply.Turns));
        Assert.Equal("the prompt", spy.Stdin);
        Assert.DoesNotContain("the prompt", spy.Args);
        foreach (var flag in new[] { "--restricted", "--strict-mcp-config", "--no-session-persistence", "dontAsk", "1.50" }) Assert.Contains(flag, spy.Args);
        Assert.True(spy.Scrubbed);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{"is_error":true,"subtype":"error_max_budget_usd"}""")]
    [InlineData("""{"is_error":false,"result":"prose"}""")]
    public void Anything_but_a_typed_answer_is_a_failure(string output) =>
        Assert.Throws<AgentException>(() => ClaudeAgent.Parse(new ProcessResult(0, output, "")));

    [Theory]
    [InlineData("GH_TOKEN", true, true)]
    [InlineData("HF_API_KEY", true, true)]
    [InlineData("AWS_SECRET_ACCESS_KEY", true, true)]
    [InlineData("ANTHROPIC_API_KEY", true, false)]
    [InlineData("ANTHROPIC_API_KEY", false, true)]
    [InlineData("PATH", false, false)]
    public void Only_the_model_login_survives(string name, bool isModelCli, bool removed) =>
        Assert.Equal(removed, SecretEnvironment.ShouldRemove(name, isModelCli));

    [Fact]
    public void A_claimed_pass_counts_only_with_a_green_run_of_our_own()
    {
        var exam = new Holdouts(new[] { "H1", "H2", "H3", "H10", "H4" }.Select(id => new Scenario(id, "R1", "", "", "", "")).ToList());
        var claims = new Verification([new("H1", ScenarioStatus.Pass, ""), new("H2", ScenarioStatus.Pass, ""), new("H3", ScenarioStatus.Pass, ""),
            new("H10", ScenarioStatus.Pass, ""), new("H9", ScenarioStatus.Pass, "")]);
        var trx = new XDocument(new XElement("r", Test("N.C.H1_Ok(x: \"a.b\")", "Passed"), Test("N.C.H2_A", "Passed"), Test("N.C.H2_B", "Failed"), Test("N.C.H10_Ok", "Passed")));

        var results = HoldoutExam.Grade(exam, claims, trx, "");

        Assert.Equal([ScenarioStatus.Pass, ScenarioStatus.Fail, ScenarioStatus.Fail, ScenarioStatus.Pass, ScenarioStatus.Fail], results.Select(r => r.Status));

        static XElement Test(string name, string outcome) => new("UnitTestResult", new XAttribute("testName", name), new XAttribute("outcome", outcome));
    }

    [Fact]
    public void Text_from_an_issue_is_not_expanded_as_a_template()
    {
        var directory = Directory.CreateTempSubdirectory().FullName;
        File.WriteAllText(Path.Combine(directory, "_shared.md"), "");
        File.WriteAllText(Path.Combine(directory, "x.md"), "{{intent}}");

        var text = new PromptBook(directory, directory).Render("x", [], new Dictionary<string, string> { ["intent"] = "{{spec}}", ["spec"] = "leaked" });

        Assert.Contains("{{spec}}", text);
    }

    [Fact]
    public async Task A_program_that_hangs_is_stopped()
    {
        if (OperatingSystem.IsWindows()) return;
        var result = await new ProcessRunner().RunAsync("sleep", ["30"], ".", timeout: TimeSpan.FromMilliseconds(200));
        Assert.Equal(124, result.ExitCode);
    }

    private sealed class Spy(string output) : IProcessRunner
    {
        public List<string> Args { get; } = [];
        public string? Stdin { get; private set; }
        public bool Scrubbed { get; private set; }
        public Task<ProcessResult> RunAsync(string exe, IEnumerable<string> args, string cwd, string? stdin, TimeSpan? timeout, bool scrubSecrets, CancellationToken ct)
        {
            Args.AddRange(args);
            (Stdin, Scrubbed) = (stdin, scrubSecrets);
            return Task.FromResult(new ProcessResult(0, output, ""));
        }
    }
}
