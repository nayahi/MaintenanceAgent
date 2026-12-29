using System.Diagnostics;
using System.Text;

namespace MaintenanceAgent.Services.Tasks;

// Starts, awaits and stops every program the app waits for (stdout/stderr capture via
// BeginOutputReadLine), for PowerShellRunner and the plugin tasks alike. Cancelling the token stops
// the program and what it started, so a run that ends early leaves no work going on.
internal static class ExternalProcessRunner
{
    // Leaves room within the 30 seconds the app has to exit once the run is cancelled.
    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(10);

    public static async Task<(int ExitCode, string StdOut, string StdErr)> RunAsync(
        string fileName, string arguments, Action<string>? onOutputLine, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName               = fileName,
            Arguments              = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true
        };

        using var process = new Process { StartInfo = psi };
        var stdout = new StringBuilder();
        var stderr = new StringBuilder();

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            stdout.AppendLine(e.Data);
            onOutputLine?.Invoke(e.Data);
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            stderr.AppendLine(e.Data);
            onOutputLine?.Invoke(e.Data);
        };

        ct.ThrowIfCancellationRequested();
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        try
        {
            await process.WaitForExitAsync(ct);
        }
        catch (OperationCanceledException)
        {
            await StopAsync(process, fileName);
            throw;
        }
        // A program that ended by itself just as the run was cancelled must not let the run go on.
        ct.ThrowIfCancellationRequested();

        return (process.ExitCode, stdout.ToString(), stderr.ToString());
    }

    // Waits until the program has exited and its output is closed, which a program it started may
    // still hold open. Never throws: the run's cancellation must get through whatever happens here.
    private static async Task StopAsync(Process process, string fileName)
    {
        try
        {
            process.Kill(entireProcessTree: true);
            using var limit = new CancellationTokenSource(StopTimeout);
            await process.WaitForExitAsync(limit.Token);
        }
        catch (Exception)
        {
            Console.Error.WriteLine(
                $"WARNING: could not stop {fileName}; it, or a program it started, may still be running.");
        }
    }

    // Get-Command <name> equivalent: resolves an executable via PATH + PATHEXT. Returns null if
    // not found rather than throwing, matching the PS7 script's own
    // "$docker = (Get-Command docker -ErrorAction SilentlyContinue)?.Source" pattern.
    public static string? FindOnPath(string exeName)
    {
        if (Path.IsPathRooted(exeName))
            return File.Exists(exeName) ? exeName : null;

        var pathExt = (Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE;.CMD;.BAT")
            .Split(';', StringSplitOptions.RemoveEmptyEntries);
        var hasExtension = Path.HasExtension(exeName);

        var pathDirs = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(';', StringSplitOptions.RemoveEmptyEntries);

        foreach (var dir in pathDirs)
        {
            if (hasExtension)
            {
                var candidate = Path.Combine(dir, exeName);
                if (File.Exists(candidate)) return candidate;
                continue;
            }

            foreach (var ext in pathExt)
            {
                var candidate = Path.Combine(dir, exeName + ext);
                if (File.Exists(candidate)) return candidate;
            }
        }

        return null;
    }
}
