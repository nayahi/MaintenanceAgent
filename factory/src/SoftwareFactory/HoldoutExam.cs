using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SoftwareFactory;

/// <summary>
/// Sits the hidden scenarios against the finished code. The verifier writes them as tests in a throwaway copy;
/// this class then runs those tests itself. A claimed pass without a green test run counts as a failure.
/// </summary>
public sealed partial class HoldoutExam(Policy policy, Crew crew, IProcessRunner processes, Git repository, string workRoot)
{
    [GeneratedRegex(@"^([A-Z]+\d+)(?:_|\W|$)", RegexOptions.IgnoreCase)]
    private static partial Regex LeadingId();

    public async Task<IReadOnlyList<ScenarioResult>> SitAsync(Holdouts holdouts, Spec spec, string commit, int round, CancellationToken ct)
    {
        var path = Path.Combine(workRoot, $"exam-{round}");
        var copy = await repository.AddWorktreeAsync(path, newBranch: null, commit);
        try
        {
            var claimed = await crew.AskAsync<Verification>("verify", path, new Dictionary<string, string>
            {
                ["spec"] = JsonSerializer.Serialize(spec, Json.Options),
                ["scenarios"] = JsonSerializer.Serialize(holdouts, Json.Options),
                ["testFile"] = policy.Holdouts.TestFile,
                ["className"] = policy.Holdouts.ClassName,
                ["project"] = policy.Holdouts.Project,
            }, ct);

            // Keep only the exam paper: if the verifier touched product code, that change is thrown away.
            var paper = Path.Combine(path, policy.Holdouts.TestFile);
            var tests = File.Exists(paper) ? await File.ReadAllTextAsync(paper, ct) : null;
            await copy.RunAsync("reset", "--hard", commit);
            await copy.RunAsync("clean", "-fdx");
            if (tests is not null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(paper)!);
                await File.WriteAllTextAsync(paper, tests, ct);
            }

            var results = Path.Combine(path, "TestResults");
            var run = await processes.RunAsync("dotnet",
                ["test", policy.Holdouts.Project, "--filter", $"FullyQualifiedName~{policy.Holdouts.ClassName}",
                 "--logger", "trx;LogFileName=exam.trx", "--results-directory", results],
                path, timeout: TimeSpan.FromMinutes(10), ct: ct);
            var trx = Path.Combine(results, "exam.trx");
            return Grade(holdouts, claimed, File.Exists(trx) ? XDocument.Load(trx) : null, run.Combined);
        }
        finally { await repository.RemoveWorktreeAsync(path); }
    }

    public static IReadOnlyList<ScenarioResult> Grade(Holdouts holdouts, Verification claimed, XDocument? trx, string output)
    {
        var outcomes = (trx?.Descendants().Where(e => e.Name.LocalName == "UnitTestResult") ?? [])
            .Select(e => (Id: LeadingId().Match(MethodName(e.Attribute("testName")?.Value ?? "")).Groups[1].Value,
                          Passed: e.Attribute("outcome")?.Value == "Passed"))
            .Where(o => o.Id.Length > 0)
            .ToLookup(o => o.Id, o => o.Passed, StringComparer.OrdinalIgnoreCase);
        var claims = claimed.Results.GroupBy(r => r.Id, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        return holdouts.Scenarios.Select(s =>
        {
            if (!claims.TryGetValue(s.Id, out var claim))
                return new ScenarioResult(s.Id, ScenarioStatus.Fail, "The verifier did not report on this scenario.");
            if (claim.Status != ScenarioStatus.Pass) return claim;
            var runs = outcomes[s.Id].ToList();
            if (runs.Count > 0 && runs.All(passed => passed)) return claim;
            return new ScenarioResult(s.Id, ScenarioStatus.Fail, runs.Count == 0
                ? $"Reported as passing, but no test for it ran. {(trx is null ? output[^Math.Min(output.Length, 1500)..] : "")}".Trim()
                : "Reported as passing, but its test fails when run independently.");
        }).ToList();
    }

    private static string MethodName(string testName)
    {
        var name = testName.Split('(')[0];
        return name[(name.LastIndexOf('.') + 1)..];
    }
}
