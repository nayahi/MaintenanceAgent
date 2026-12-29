using System.Globalization;

namespace SoftwareFactory;

public sealed record Diff(string Patch, IReadOnlyList<string> Files, IReadOnlyList<string> DeletedFiles, int ChangedLines)
{
    /// <summary>The added (+) or removed (-) lines, numbered as in the file they are in now or were in before.</summary>
    public IEnumerable<PatchLine> Lines(char sign)
    {
        var (file, number, inHunk) = ("", 0, false);
        foreach (var raw in Patch.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.StartsWith("diff --git ", StringComparison.Ordinal))
            {
                inHunk = false;
                file = line[(line.LastIndexOf(" b/", StringComparison.Ordinal) + 3)..];
            }
            else if (line.StartsWith("@@", StringComparison.Ordinal))
            {
                inHunk = true;
                number = int.Parse(line.Split(' ')[sign == '+' ? 2 : 1].TrimStart('+', '-').Split(',')[0], CultureInfo.InvariantCulture);
            }
            // Header lines (--- a/x, +++ b/x) come before the first hunk, so a removed "-- comment" still counts.
            else if (inHunk && line.Length > 0 && (line[0] == sign || line[0] == ' '))
            {
                if (line[0] == sign) yield return new PatchLine(file, number, line[1..]);
                number++;
            }
        }
    }
}

public sealed record PatchLine(string File, int Number, string Text);

/// <summary>All git writes happen here, in code. No agent is given a git command that can change history.</summary>
public sealed class Git(IProcessRunner processes, string directory)
{
    public string Directory { get; } = directory;

    public async Task<string> RunAsync(params string[] args)
    {
        // Code an agent wrote runs during the tests and could leave a hook behind, so hooks are off,
        // and only the two commands that talk to the server see a credential.
        var result = await processes.RunAsync("git", ["-c", "core.hooksPath=/dev/null", .. args], Directory, scrubSecrets: args[0] is not ("push" or "fetch"));
        return result.Ok ? result.StdOut
            : throw new InvalidOperationException($"git {args[0]} failed: {result.Combined.Trim()}");
    }

    public async Task<string> HeadAsync() => (await RunAsync("rev-parse", "HEAD")).Trim();

    public async Task<Git> AddWorktreeAsync(string path, string? newBranch, string from)
    {
        await RunAsync(newBranch is null
            ? ["worktree", "add", "--detach", path, from]
            : ["worktree", "add", "-b", newBranch, path, from]);
        return new Git(processes, path);
    }

    public async Task RemoveWorktreeAsync(string path) => await RunAsync("worktree", "remove", "--force", path);

    public async Task<Diff> DiffAsync(string from)
    {
        await RunAsync("add", "-A");
        var names = (await RunAsync("-c", "core.quotepath=off", "diff", "--cached", "--no-renames", "--name-status", from))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.TrimEnd('\r').Split('\t', 2)).ToList();
        var lines = (await RunAsync("diff", "--cached", "--no-renames", "--numstat", from))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Sum(line => line.Split('\t').Take(2).Sum(n => int.TryParse(n, out var v) ? v : 0));
        return new Diff(
            await RunAsync("diff", "--cached", "--no-renames", from),
            names.Select(n => n[1]).ToList(),
            names.Where(n => n[0] == "D").Select(n => n[1]).ToList(),
            lines);
    }

    public async Task CommitAsync(string message)
    {
        await RunAsync("add", "-A");
        if ((await RunAsync("diff", "--cached", "--name-only")).Trim().Length > 0)
            await RunAsync("commit", "-m", message);
    }
}
