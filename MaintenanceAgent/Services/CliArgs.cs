using MaintenanceAgent.Models;

namespace MaintenanceAgent.Services;

public static class CliArgs
{
    public static MaintenanceRunOptions Parse(string[] args)
    {
        var deepClean = args.Contains("--deep-clean", StringComparer.OrdinalIgnoreCase);
        var cleanMode = deepClean || args.Contains("--clean", StringComparer.OrdinalIgnoreCase);

        var tasks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "--task", StringComparison.OrdinalIgnoreCase))
                tasks.Add(args[i + 1]);
        }

        return new MaintenanceRunOptions(cleanMode, deepClean, tasks);
    }

    // Works on the raw args: Parse's task set has already dropped a trailing --task.
    public static IReadOnlyList<string> FindTaskErrors(string[] args, IReadOnlySet<string> registeredNames)
    {
        const string hint = "Run --list-tasks to see available names.";

        var errors = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (!string.Equals(args[i], "--task", StringComparison.OrdinalIgnoreCase))
                continue;

            if (i == args.Length - 1)
                errors.Add($"ERROR: --task needs a task name. {hint}");
            else if (args[i + 1].StartsWith("--", StringComparison.Ordinal))
                errors.Add($"ERROR: --task needs a task name, but was followed by '{args[i + 1]}'. {hint}");
            else if (!registeredNames.Contains(args[i + 1]))
                errors.Add($"ERROR: --task '{args[i + 1]}' does not match any registered task. {hint}");
        }

        return errors.Distinct().ToList();
    }
}
