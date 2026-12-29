using System.Diagnostics;
using Xunit;

namespace MaintenanceAgent.Tests;

// Runs the built app as a child process, because the exit code and "nothing was started" only show from outside.
public sealed class ProgramTaskArgumentTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;

    private string ReportDirectory => Path.Combine(_directory, "reports");

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Theory]
    [InlineData("--task", "ERROR: --task needs a task name. Run --list-tasks to see available names.")]
    [InlineData("--task docker --task", "ERROR: --task needs a task name. Run --list-tasks to see available names.")]
    [InlineData("--Task --clean", "ERROR: --task needs a task name, but was followed by '--clean'. Run --list-tasks to see available names.")]
    [InlineData("--task --task docker", "ERROR: --task needs a task name, but was followed by '--task'. Run --list-tasks to see available names.")]
    [InlineData("--task docker --task dokcer --deep-clean", "ERROR: --task 'dokcer' does not match any registered task. Run --list-tasks to see available names.")]
    [InlineData("--task ", "ERROR: --task '' does not match any registered task. Run --list-tasks to see available names.")]
    public async Task A_bad_task_value_stops_the_run_before_it_starts(string line, string expected)
    {
        var run = await RunAppAsync("dummy-key", line.Split(' '));

        Assert.Equal(1, run.ExitCode);
        Assert.Contains(expected, run.Error.ReplaceLineEndings("\n").Split('\n'));
        Assert.DoesNotContain("WARNING:", run.Error);
        Assert.Equal("", run.Output);
        AssertNothingRecorded();
    }

    [Fact]
    public async Task A_valid_task_name_gets_past_the_check()
    {
        var run = await RunAppAsync("dummy-key", "--task", "DOCKER");

        // The stand-in for PowerShell cannot be executed, so the run ends at the scan.
        Assert.Equal(3, run.ExitCode);
        Assert.Contains("MaintenanceAgent starting", run.Output);
        Assert.DoesNotContain("ERROR: --task", run.Error);
    }

    [Theory]
    [InlineData("--task --list-tasks")]
    [InlineData("--list-tasks --task dokcer")]
    [InlineData("--list-tasks --task")]
    public async Task Listing_tasks_wins_over_a_bad_task_value(string line)
    {
        var run = await RunAppAsync("dummy-key", line.Split(' '));

        Assert.Equal(0, run.ExitCode);
        Assert.Contains("docker", run.Output);
        Assert.Contains("onedrive", run.Output);
        Assert.DoesNotContain("MaintenanceAgent starting", run.Output);
        Assert.Equal("", run.Error);
        AssertNothingRecorded();
    }

    [Theory]
    [InlineData("--task")]
    [InlineData("--task --clean")]
    [InlineData("--task dokcer")]
    public async Task A_missing_api_key_is_reported_instead_of_the_task_error(string line)
    {
        var run = await RunAppAsync(apiKey: null, line.Split(' '));

        Assert.Equal(1, run.ExitCode);
        Assert.Contains("ERROR: Environment variable 'HF_API_KEY' is not set.", run.Error);
        Assert.DoesNotContain("--task", run.Error);
        Assert.Equal("", run.Output);
        AssertNothingRecorded();
    }

    // The app creates the report directory on start-up, so look for history and report files inside it.
    private void AssertNothingRecorded() =>
        Assert.False(Directory.Exists(ReportDirectory) && Directory.EnumerateFileSystemEntries(ReportDirectory).Any());

    private async Task<(int ExitCode, string Output, string Error)> RunAppAsync(string? apiKey, params string[] args)
    {
        // Safety net: PowerShell is replaced by a file that exists but cannot be executed, so even a run that
        // wrongly gets past the check stops at the scan, before any plugin task or AI call can touch anything.
        var notPowerShell = Path.Combine(_directory, "not-pwsh.txt");
        File.WriteAllText(notPowerShell, "not a program");

        var startInfo = new ProcessStartInfo
        {
            FileName               = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") is { Length: > 0 } host ? host : "dotnet",
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false
        };
        startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "MaintenanceAgent.dll"));
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);

        startInfo.Environment["MAINTENANCE_REPORT_DIR"]  = ReportDirectory;
        startInfo.Environment["MAINTENANCE_PWSH_PATH"]   = notPowerShell;
        startInfo.Environment["MAINTENANCE_SCRIPT_PATH"] = Path.Combine(_directory, "no-such-script.ps1");
        if (apiKey is null)
            startInfo.Environment.Remove("HF_API_KEY");
        else
            startInfo.Environment["HF_API_KEY"] = apiKey;

        using var process = Process.Start(startInfo)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            var error = process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            return (process.ExitCode, await output, await error);
        }
        finally
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
    }
}
