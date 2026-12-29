using System.Diagnostics;
using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

// Runs the built program. Never pass --clean, --deep-clean or a real task name here: if the
// check under test ever regressed, those could delete files on the machine running the tests.
public sealed class ProgramTests : IDisposable
{
    private const string MissingValue =
        "ERROR: --task needs a task name. Run --list-tasks to see available names.";
    private const string UnknownName =
        "ERROR: --task 'dokcer' does not match any registered task. Run --list-tasks to see available names.";

    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Theory]
    [InlineData(MissingValue, "--task")]
    [InlineData(MissingValue, "--task", "")]
    [InlineData(UnknownName, "--task", "dokcer")]
    public async Task A_faulty_task_stops_the_program_before_anything_starts(string error, params string[] args)
    {
        var (exitCode, stdout, stderr) = await RunAsync("dummy-key", args);

        Assert.Equal(1, exitCode);
        Assert.Equal([error], stderr);
        Assert.DoesNotContain("MaintenanceAgent starting", stdout);
        Assert.Empty(Directory.EnumerateFileSystemEntries(_directory));
    }

    [Theory]
    [InlineData("--task", "--list-tasks")]
    [InlineData("--list-tasks", "--task", "dokcer")]
    public async Task Listing_tasks_wins_over_a_faulty_task(params string[] args)
    {
        var (exitCode, stdout, stderr) = await RunAsync("dummy-key", args);

        Assert.Equal(0, exitCode);
        Assert.Empty(stderr);
        Assert.Contains("docker", stdout);
        Assert.Contains("onedrive", stdout);
    }

    [Fact]
    public async Task A_missing_api_key_is_reported_before_a_faulty_task()
    {
        var (exitCode, _, stderr) = await RunAsync(apiKey: null, "--task");

        Assert.Equal(1, exitCode);
        Assert.Contains("ERROR: Environment variable 'HF_API_KEY' is not set.", stderr);
    }

    private async Task<(int ExitCode, string Stdout, string[] Stderr)> RunAsync(string? apiKey, params string[] args)
    {
        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false
        };
        psi.ArgumentList.Add(typeof(CliArgs).Assembly.Location);
        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        psi.Environment.Remove("HF_API_KEY");
        if (apiKey is not null)
            psi.Environment["HF_API_KEY"] = apiKey;
        psi.Environment["MAINTENANCE_REPORT_DIR"] = _directory;
        // No such file, so a regression cannot start a real scan.
        psi.Environment["MAINTENANCE_SCRIPT_PATH"] = Path.Combine(_directory, "no-such-script.ps1");

        using var process = Process.Start(psi)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        return (process.ExitCode, await stdout, (await stderr).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
