using System.Globalization;
using System.Text.Json;
using SoftwareFactory;

const string Usage = """
    factory check                        see whether this machine can run the factory
    factory run <intent.md>... [--merge] build local intents; --merge brings each into the current branch
    factory intake                       rate the stories in the inbox (GitHub and Jira) and queue them
    factory panel [port]                 open the signal panel in a browser on this machine
    factory work                         work through GitHub issues labelled 'factory:ready'
    factory observe <workflow-run-id>    turn a failed workflow run into an issue
    factory retro [--issue]              study past runs and propose changes to the factory
    factory report                       summarise past runs
    """;

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };

try
{
    var processes = new ProcessRunner();
    var root = await FindRootAsync(processes);
    var home = Path.Combine(root, "factory");
    var policy = Policy.Load(Path.Combine(home, "policy.json"));
    var prompts = new PromptBook(Path.Combine(home, "prompts"), Path.Combine(root, ".claude", "skills"));
    var app = new App(policy, prompts, new ClaudeAgent(processes), processes, root, Console.WriteLine, Jira.FromEnvironment(policy.Intake.JiraQuery));

    return args switch
    {
        ["check"] => await app.CheckAsync(),
        ["run", .. var rest] when rest.Any(a => !a.StartsWith("--")) =>
            await app.RunLocalAsync(rest.Where(a => !a.StartsWith("--")).ToList(), rest.Contains("--merge"), stop.Token),
        ["intake"] => await app.IntakeAsync(stop.Token),
        ["panel"] => await Panel.RunAsync(await app.GitHubAsync(), app.IntakeAsync, policy.Intake, root, 5080, stop.Token),
        ["panel", var port] when int.TryParse(port, out var number) => await Panel.RunAsync(await app.GitHubAsync(), app.IntakeAsync, policy.Intake, root, number, stop.Token),
        ["work"] => await app.WorkAsync(stop.Token),
        ["observe", var id] when long.TryParse(id, CultureInfo.InvariantCulture, out var runId) => await app.ObserveAsync(runId),
        ["retro", .. var rest] => await app.RetroAsync(rest.Contains("--issue"), stop.Token),
        ["report"] => app.Report(),
        _ => Fail(Usage, 64),
    };
}
catch (OperationCanceledException) { return Fail("Stopped.", 130); }
catch (Exception ex) when (ex is InvalidOperationException or IOException or JsonException or InvalidDataException or ParkException) { return Fail(ex.Message, 1); }

static int Fail(string message, int code) { Console.Error.WriteLine(message); return code; }

static async Task<string> FindRootAsync(IProcessRunner processes)
{
    var result = await processes.RunAsync("git", ["rev-parse", "--show-toplevel"], Environment.CurrentDirectory);
    return result.Ok ? Path.GetFullPath(result.StdOut.Trim()) : throw new InvalidOperationException("Run this inside the repository.");
}
