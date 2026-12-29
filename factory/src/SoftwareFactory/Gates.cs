using System.Text.RegularExpressions;

namespace SoftwareFactory;

public sealed record GateResult(string Name, bool Passed, string Detail);

/// <summary>The brakes. Plain code with no model in it, so nothing here can be talked round.</summary>
public sealed partial class Gates(Policy policy, IProcessRunner processes)
{
    [GeneratedRegex(@"-----BEGIN [A-Z ]*PRIVATE KEY-----|\bAKIA[0-9A-Z]{16}\b|\bgh[pousr]_[A-Za-z0-9]{36,}|\bgithub_pat_[A-Za-z0-9_]{40,}|\bhf_[A-Za-z0-9]{30,}|\bsk-[A-Za-z0-9_-]{32,}|\bxox[abpr]-[A-Za-z0-9-]{10,}|(?i:password|pwd)\s*=\s*[^;\s""'{$<]{6,};")]
    private static partial Regex Secret();

    [GeneratedRegex(@"^\s*\[(Fact|Theory|InlineData)\b")]
    private static partial Regex TestAttribute();

    [GeneratedRegex(@"\bSkip\s*=|#pragma\s+warning\s+disable|\[(?:\w+\.)*(?:SuppressMessage|ExcludeFromCodeCoverage)|<NoWarn>|<IsTestProject>\s*false")]
    private static partial Regex Silencer();

    public IReadOnlyList<GateResult> InspectDiff(Diff diff)
    {
        var added = Lines(diff.Patch, '+').ToList();
        var removed = Lines(diff.Patch, '-').ToList();

        var frozen = diff.Files.Where(f => Glob.MatchesAny(policy.Paths.Frozen, f)).ToList();
        var leaks = added.Where(l => Secret().IsMatch(l.Text)).Select(l => l.File).Distinct().ToList();
        var silenced = added.Where(l => Silencer().IsMatch(l.Text)).Select(l => $"{l.File}: {l.Text.Trim()}").ToList();
        var deletedTests = diff.DeletedFiles.Where(f => Glob.MatchesAny(policy.Paths.Tests, f)).ToList();
        var netTests = added.Count(l => TestAttribute().IsMatch(l.Text)) - removed.Count(l => TestAttribute().IsMatch(l.Text));

        return
        [
            Check("frozen paths", frozen.Count == 0, $"These files are outside your reach, restore them: {string.Join(", ", frozen)}"),
            // The value itself is not repeated: this text goes into prompts, logs and a public issue.
            Check("secrets", leaks.Count == 0, $"Something that looks like a credential was added in: {string.Join(", ", leaks)}"),
            Check("tests kept", deletedTests.Count == 0 && netTests >= 0,
                $"Tests may be added or changed, never dropped. Deleted files: {string.Join(", ", deletedTests)}. Net test cases: {netTests}."),
            Check("checks not silenced", silenced.Count == 0, $"Fix the cause instead of silencing the check: {string.Join(" | ", silenced)}"),
            Check("size", diff.ChangedLines <= policy.Limits.MaxChangedLines,
                $"{diff.ChangedLines} changed lines, the limit is {policy.Limits.MaxChangedLines}. Find a smaller change."),
        ];
    }

    public async Task<IReadOnlyList<GateResult>> RunAsync(Git worktree, string baseCommit, CancellationToken ct)
    {
        var diff = await worktree.DiffAsync(baseCommit);
        var results = InspectDiff(diff).ToList();
        // Building runs whatever the project files say, so a diff that broke a rule above is not built at all.
        if (results.Any(r => !r.Passed)) return results;

        foreach (var gate in policy.Gates)
        {
            var run = await processes.RunAsync(gate.Exe, gate.Args, worktree.Directory, timeout: TimeSpan.FromMinutes(10), ct: ct);
            var passed = run.Ok && (gate.FailIfOutputMatches is null || !Regex.IsMatch(run.Combined, gate.FailIfOutputMatches));
            results.Add(Check(gate.Name, passed, Tail(run.Combined, 4000)));
            if (!passed) break;
        }
        return results;
    }

    private static GateResult Check(string name, bool passed, string detail) => new(name, passed, passed ? "" : detail);

    private static string Tail(string text, int max) => text.Length <= max ? text.Trim() : "..." + text[^max..].Trim();

    private static IEnumerable<(string File, string Text)> Lines(string patch, char sign)
    {
        var file = "";
        var inHunk = false;
        foreach (var raw in patch.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.StartsWith("diff --git ", StringComparison.Ordinal))
            {
                inHunk = false;
                file = line[(line.LastIndexOf(" b/", StringComparison.Ordinal) + 3)..];
            }
            else if (line.StartsWith("@@", StringComparison.Ordinal)) inHunk = true;
            // Header lines (--- a/x, +++ b/x) come before the first hunk, so a removed "-- comment" still counts.
            else if (inHunk && line.Length > 0 && line[0] == sign) yield return (file, line[1..]);
        }
    }
}
