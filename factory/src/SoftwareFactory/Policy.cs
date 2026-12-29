using System.Text.Json;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

public sealed record RoleConfig(string Model, string Effort, decimal MaxUsd, IReadOnlyList<string> Tools, IReadOnlyList<string> Allow,
    IReadOnlyList<string> Skills, string? Prompt = null);
public sealed record Rung(string Model, string Effort);
public sealed record Limits(decimal MaxRunUsd, int MaxFailures, int ReplanAfter, int StageTimeoutMinutes, int MaxChangedLines, int MaxSlices, int MaxItemsPerSession);
public sealed record GateCommand(string Name, string Exe, IReadOnlyList<string> Args, string? FailIfOutputMatches = null)
{
    /// <summary>MSBuild needs some paths in full, so {root} stands for the checkout being tested.</summary>
    public IReadOnlyList<string> ArgsIn(string directory) => Args.Select(a => a.Replace("{root}", directory)).ToList();
}
public sealed record HoldoutConfig(string TestFile, string ClassName, string Project, double MinProvenShare);
public sealed record PathRules(IReadOnlyList<string> Frozen, IReadOnlyList<string> Guarded, IReadOnlyList<string> Tests);
/// <summary>Repeating this many meaningful lines that exist elsewhere in these files is a duplicate.</summary>
public sealed record DuplicateRule(int MinLines, IReadOnlyList<string> Files);
/// <param name="Bands">The lowest score for priority 1, 2, 3... Anything below the last one gets the next number.</param>
/// <param name="AgeDays">After each stretch of this many days a waiting story moves up one priority.</param>
public sealed record IntakeRules(IReadOnlyList<double> Bands, int AgeDays, int MaxStories, string JiraQuery, bool CopyJiraToPublicRepository);
public sealed record DecisionRules(double AppealBelowConfidence, IReadOnlyList<string> HardStops);

public sealed record Policy(
    IReadOnlyDictionary<string, RoleConfig> Roles, IReadOnlyList<Rung> BuilderLadder, Limits Limits,
    IReadOnlyList<GateCommand> Gates, HoldoutConfig Holdouts, PathRules Paths, DecisionRules Decisions,
    DuplicateRule Duplicates, IntakeRules Intake)
{
    public static Policy Load(string path)
    {
        var policy = JsonSerializer.Deserialize<Policy>(File.ReadAllText(path), Json.Options)
            ?? throw new InvalidDataException($"{path} is empty.");
        string[] needed = ["intake", "triage", "wayfind", "route", "decide", "appeal", "spec", "holdout", "plan", "build", "docs", "verify", "review", "review2", "retro"];
        var missing = needed.Where(r => !policy.Roles.ContainsKey(r)).ToList();
        if (missing.Count > 0) throw new InvalidDataException($"{path} has no entry for: {string.Join(", ", missing)}.");
        var unskilled = policy.Roles.Where(r => r.Value.Skills is not { Count: > 0 }).Select(r => r.Key).ToList();
        if (unskilled.Count > 0) throw new InvalidDataException($"{path} gives no skill to: {string.Join(", ", unskilled)}.");
        if (policy.BuilderLadder.Count == 0 || policy.Gates.Count == 0)
            throw new InvalidDataException($"{path} needs at least one builder rung and one gate.");
        return policy;
    }
}

public static class Glob
{
    /// <summary>Supports ** (any depth), * (within one folder) and literal text. Matching ignores case, as Windows does.</summary>
    public static bool Matches(string pattern, string path)
    {
        var regex = Regex.Escape(pattern).Replace(@"\*\*/", "(?:.*/)?").Replace(@"\*\*", ".*").Replace(@"\*", "[^/]*");
        return Regex.IsMatch(path.Replace('\\', '/'), $"^{regex}$", RegexOptions.IgnoreCase);
    }

    public static bool MatchesAny(IEnumerable<string> patterns, string path) => patterns.Any(p => Matches(p, path));
}
