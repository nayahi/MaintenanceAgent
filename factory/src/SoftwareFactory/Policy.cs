using System.Text.Json;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

public sealed record RoleConfig(string Model, string Effort, decimal MaxUsd, IReadOnlyList<string> Tools, IReadOnlyList<string> Allow);
public sealed record Rung(string Model, string Effort);
public sealed record Limits(decimal MaxRunUsd, int MaxFailures, int ReplanAfter, int StageTimeoutMinutes, int MaxChangedLines, int MaxSlices, int MaxItemsPerSession);
public sealed record GateCommand(string Name, string Exe, IReadOnlyList<string> Args, string? FailIfOutputMatches = null);
public sealed record HoldoutConfig(string TestFile, string ClassName, string Project, double MinProvenShare);
public sealed record PathRules(IReadOnlyList<string> Frozen, IReadOnlyList<string> Guarded, IReadOnlyList<string> Tests);
public sealed record DecisionRules(double AppealBelowConfidence, IReadOnlyList<string> HardStops);

public sealed record Policy(
    IReadOnlyDictionary<string, RoleConfig> Roles, IReadOnlyList<Rung> BuilderLadder, Limits Limits,
    IReadOnlyList<GateCommand> Gates, HoldoutConfig Holdouts, PathRules Paths, DecisionRules Decisions)
{
    public static Policy Load(string path)
    {
        var policy = JsonSerializer.Deserialize<Policy>(File.ReadAllText(path), Json.Options)
            ?? throw new InvalidDataException($"{path} is empty.");
        string[] needed = ["triage", "wayfind", "route", "decide", "appeal", "spec", "holdout", "plan", "build", "docs", "verify", "review", "review2", "retro"];
        var missing = needed.Where(r => !policy.Roles.ContainsKey(r)).ToList();
        if (missing.Count > 0) throw new InvalidDataException($"{path} has no entry for: {string.Join(", ", missing)}.");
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
