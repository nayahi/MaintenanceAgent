using MaintenanceAgent.Models;

namespace MaintenanceAgent.Services;

public static class CliArgs
{
    public static MaintenanceRunOptions Parse(string[] args)
    {
        var deepClean = args.Contains("--deep-clean", StringComparer.OrdinalIgnoreCase);
        var cleanMode = deepClean || args.Contains("--clean", StringComparer.OrdinalIgnoreCase);

        var tasks = TaskValues(args).OfType<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new MaintenanceRunOptions(cleanMode, deepClean, tasks);
    }

    /// <summary>Error lines for missing or unknown --task values; empty when every one is usable.</summary>
    public static IReadOnlyList<string> FindTaskErrors(string[] args, IEnumerable<string> registeredNames)
    {
        const string Hint = "Run --list-tasks to see available names.";

        var values = TaskValues(args).ToList();
        var known = registeredNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var errors = new List<string>();

        if (values.Contains(null))
            errors.Add($"ERROR: --task needs a task name. {Hint}");

        foreach (var name in values.OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).Where(n => !known.Contains(n)))
            errors.Add($"ERROR: --task '{name}' does not match any registered task. {Hint}");

        return errors;
    }

    // One entry per --task: the argument after it, or null when there is no usable one.
    private static IEnumerable<string?> TaskValues(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            if (!string.Equals(args[i], "--task", StringComparison.OrdinalIgnoreCase))
                continue;

            var next = i + 1 < args.Length ? args[i + 1] : null;
            yield return string.IsNullOrWhiteSpace(next) || next.StartsWith("--", StringComparison.Ordinal) ? null : next;
        }
    }
}
