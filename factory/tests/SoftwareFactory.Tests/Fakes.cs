using System.Text.Json;
using System.Xml.Linq;
using SoftwareFactory;

namespace SoftwareFactory.Tests;

/// <summary>Plays the models. Each role answers from a script and may touch the worktree like a real builder.</summary>
internal sealed class ScriptedAgent : IAgent
{
    private readonly Dictionary<string, Func<AgentRequest, object>> _script = [];
    public List<AgentRequest> Calls { get; } = [];
    public decimal CostPerCall { get; set; } = 0.10m;

    public ScriptedAgent On(string role, Func<AgentRequest, object> answer) { _script[role] = answer; return this; }
    public ScriptedAgent On(string role, object answer) => On(role, _ => answer);

    public Task<AgentReply> RunAsync(AgentRequest request, CancellationToken ct)
    {
        Calls.Add(request);
        return Task.FromResult(new AgentReply(JsonSerializer.Serialize(_script[request.Role](request), Json.Options), CostPerCall, 1));
    }
}

/// <summary>Real git, pretend dotnet.</summary>
internal sealed class FakeDotnet : IProcessRunner
{
    private readonly ProcessRunner _real = new();
    public FakeGitHub? GitHub { get; set; }
    public Func<string, bool> GatePasses { get; set; } = _ => true;
    public Func<string, IEnumerable<(string Test, bool Passed)>> Exam { get; set; } = _ => [("X.FactoryExamTests.H1_Works", true)];

    public Task<ProcessResult> RunAsync(string exe, IEnumerable<string> args, string cwd, string? stdin = null,
        TimeSpan? timeout = null, bool scrubSecrets = true, CancellationToken ct = default)
    {
        var list = args.ToList();
        if (exe == "gh" && GitHub is not null) return Task.FromResult(GitHub.Answer(list, stdin));
        if (exe != "dotnet") return _real.RunAsync(exe, list, cwd, stdin, timeout, scrubSecrets, ct);
        var at = list.IndexOf("--results-directory");
        if (at < 0) return Task.FromResult(new ProcessResult(GatePasses(cwd) ? 0 : 1, "gate output", ""));
        Directory.CreateDirectory(list[at + 1]);
        new XDocument(new XElement("TestRun", Exam(cwd).Select(t => new XElement("UnitTestResult",
            new XAttribute("testName", t.Test), new XAttribute("outcome", t.Passed ? "Passed" : "Failed"))))).Save(Path.Combine(list[at + 1], "exam.trx"));
        return Task.FromResult(new ProcessResult(0, "", ""));
    }
}

/// <summary>A throwaway repository, plus a factory whose models are scripted to succeed unless a test says otherwise.</summary>
internal sealed class Workshop : IDisposable
{
    public const string HiddenText = "the-hidden-scenario-text";
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "factory-tests", Guid.NewGuid().ToString("N"));
    public FakeDotnet Processes { get; } = new();
    public ScriptedAgent Agent { get; } = new();
    public Policy Policy { get; set; } = Policy.Load(Path.Combine(FactoryHome, "policy.json"));
    public Git Git { get; }
    public static readonly WorkItem Item = new("demo", "Add a greeting", "Say hello.");

    public static string FactoryHome { get; } = FindHome();
    public static PromptBook Prompts => new(Path.Combine(FactoryHome, "prompts"), Path.Combine(FactoryHome, "..", ".claude", "skills"));

    private Workshop()
    {
        Directory.CreateDirectory(Root);
        Git = new Git(Processes, Root);
    }

    public static async Task<Workshop> OpenAsync()
    {
        var shop = new Workshop();
        await shop.Git.RunAsync("init", "-q", "-b", "main");
        await shop.Git.RunAsync("config", "user.email", "factory@example.com");
        await shop.Git.RunAsync("config", "user.name", "Factory Tests");
        await shop.Git.RunAsync("config", "commit.gpgsign", "false");
        File.WriteAllText(Path.Combine(shop.Root, "app.txt"), "one\n");
        await shop.Git.CommitAsync("first");
        shop.Agent
            .On("triage", new Triage(TriageVerdict.Build, "clear", Risk.Low, []))
            .On("spec", new Spec("s", [new("R1", "Greets")], [], [], []))
            .On("holdout", new Holdouts([new("H1", "R1", HiddenText, HiddenText, HiddenText, HiddenText)]))
            .On("plan", new Plan("a", [new("One place greets", "none", "One caller", "It is the simplest")], [], [], [new("Greeting", "g", ["R1"])], []))
            .On("build", r => { File.AppendAllText(Path.Combine(r.Directory, "app.txt"), "hello\n"); return new BuildReport("done", [], []); })
            .On("docs", new BuildReport("nothing to document", [], []))
            .On("verify", new Verification([new("H1", ScenarioStatus.Pass, "ok")]))
            .On("review", new Review(ReviewVerdict.Approve, "good", []))
            .On("review2", new Review(ReviewVerdict.Approve, "good", []))
            .On("decide", new Rulings([Rule("A")]))
            .On("appeal", Rule("B"));
        return shop;
    }

    public static Ruling Rule(string choice, double confidence = 0.9, bool reversible = true, string hardStop = "none") =>
        new(1, choice, "because", confidence, reversible, hardStop, "few");

    public string[] UnfinishedFiles => Directory.GetFiles(Path.Combine(Root, ".factory", "unfinished"), "*", SearchOption.AllDirectories);

    public Task<RunResult> RunAsync(WorkItem? item = null) =>
        new Pipeline(Policy, Prompts, Agent, Processes, Root, _ => { }).RunAsync(item ?? Item);

    public DecisionDesk Desk(Ledger ledger) =>
        new(Policy, new Crew(Policy, Prompts, Agent, ledger), ledger, Root);

    private static string FindHome()
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (at is not null && !File.Exists(Path.Combine(at.FullName, "policy.json"))) at = at.Parent;
        return at?.FullName ?? throw new InvalidOperationException("policy.json not found above the test output.");
    }

    public void Dispose()
    {
        foreach (var file in Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
        Directory.Delete(Root, recursive: true);
    }
}
