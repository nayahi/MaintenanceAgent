using System.Diagnostics;
using System.Text.Json;

namespace SoftwareFactory;

public sealed record LiveRun(string Id, string Title, DateTimeOffset StartedAt, string? Stage, string? Actor, DateTimeOffset Since,
    decimal CostUsd, IReadOnlyList<StageEvent> Events, int ProcessId);

/// <summary>Lets the panel see a run that another process on this machine is working on.</summary>
public sealed class LiveFile(string repository, string id)
{
    private static string DirectoryIn(string repository) => Path.Combine(repository, ".factory", "live");
    private readonly string _path = Path.Combine(DirectoryIn(repository), $"{id}.json");

    public void Write(LiveRun run)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            // Moved into place, so a reader never sees half a file.
            File.WriteAllText(_path + ".new", JsonSerializer.Serialize(run, Json.Options));
            File.Move(_path + ".new", _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Being watched must never stop the work. */ }
    }

    public void Delete()
    {
        try { File.Delete(_path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Its process ends soon, and then it no longer counts. */ }
    }

    public static IReadOnlyList<LiveRun> ReadAll(string repository)
    {
        if (!Directory.Exists(DirectoryIn(repository))) return [];
        List<LiveRun> runs = [];
        foreach (var file in Directory.EnumerateFiles(DirectoryIn(repository), "*.json"))
            try
            {
                if (JsonSerializer.Deserialize<LiveRun>(File.ReadAllText(file), Json.Options) is { } run && IsRunning(run.ProcessId)) runs.Add(run);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { /* It ended, or it is being replaced. The next look gets it. */ }
        return runs.OrderBy(r => r.StartedAt).ToList();
    }

    /// <summary>A factory that was killed leaves its file behind.</summary>
    private static bool IsRunning(int process)
    {
        try { using var p = Process.GetProcessById(process); return !p.HasExited; }
        catch (ArgumentException) { return false; }
    }
}
