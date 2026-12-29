namespace SoftwareFactory;

/// <summary>Brings a finished branch up to date with its target and proves the combination, not just the branch.</summary>
public sealed class Publisher(Policy policy, IProcessRunner processes, Git repository)
{
    /// <returns>Null when the branch is ready to merge, otherwise why it is not.</returns>
    public async Task<string?> PrepareAsync(string branch, string target, CancellationToken ct)
    {
        var targetCommit = (await repository.RunAsync("rev-parse", target)).Trim();
        var mergeBase = (await repository.RunAsync("merge-base", branch, targetCommit)).Trim();
        if (mergeBase == targetCommit) return null;

        var root = Path.Combine(Path.GetTempPath(), "software-factory", $"merge-{Guid.NewGuid().ToString("N")[..6]}");
        await repository.RunAsync("worktree", "add", root, branch);
        try
        {
            var worktree = new Git(processes, root);
            try { await worktree.RunAsync("merge", "--no-edit", targetCommit); }
            catch (InvalidOperationException ex) { return $"It no longer merges cleanly: {ex.Message}"; }
            // Two changes can each pass alone and fail together, so the checks run again on the merged code.
            // The path rules already passed on the branch, which now also carries its own ledger entry.
            foreach (var gate in policy.Gates)
            {
                var run = await processes.RunAsync(gate.Exe, gate.ArgsIn(root), root, ct: ct);
                if (!run.Ok) return $"'{gate.Name}' fails once merged with {target}.";
            }
            return null;
        }
        finally { await repository.RemoveWorktreeAsync(root); }
    }
}
