using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

public sealed record ProcessResult(int ExitCode, string StdOut, string StdErr)
{
    public bool Ok => ExitCode == 0;
    public string Combined => StdErr.Length == 0 ? StdOut : $"{StdOut}\n{StdErr}";
}

public interface IProcessRunner
{
    Task<ProcessResult> RunAsync(string exe, IEnumerable<string> args, string cwd, string? stdin = null,
        TimeSpan? timeout = null, bool scrubSecrets = true, CancellationToken ct = default);
}

public static partial class SecretEnvironment
{
    [GeneratedRegex("TOKEN|SECRET|PASSWORD|PASSWD|CREDENTIAL|PRIVATE|_KEY$|_KEY_ID$|^KEY$", RegexOptions.IgnoreCase)]
    private static partial Regex LooksSecret();

    // The model CLI needs its own login, so those two families stay. Everything else that looks like a
    // credential (GitHub, cloud, HF_API_KEY...) never reaches an agent or a build it triggers.
    public static bool ShouldRemove(string name, bool keepModelLogin) =>
        LooksSecret().IsMatch(name)
        && !(keepModelLogin && (name.StartsWith("ANTHROPIC_", StringComparison.OrdinalIgnoreCase)
                             || name.StartsWith("CLAUDE", StringComparison.OrdinalIgnoreCase)));
}

public sealed class ProcessRunner : IProcessRunner
{
    public async Task<ProcessResult> RunAsync(string exe, IEnumerable<string> args, string cwd, string? stdin = null,
        TimeSpan? timeout = null, bool scrubSecrets = true, CancellationToken ct = default)
    {
        var info = new ProcessStartInfo(exe)
        {
            WorkingDirectory = cwd,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
        };
        // ArgumentList, never a shell string: issue text can end up in an argument.
        foreach (var arg in args) info.ArgumentList.Add(arg);

        if (scrubSecrets)
        {
            var isModelCli = Path.GetFileNameWithoutExtension(exe).Equals("claude", StringComparison.OrdinalIgnoreCase);
            foreach (var name in info.Environment.Keys.Where(k => SecretEnvironment.ShouldRemove(k, isModelCli)).ToList())
                info.Environment.Remove(name);
            // Asks Claude Code to drop its own login from the commands it runs in turn. On Linux that needs bubblewrap and socat.
            if (isModelCli) info.Environment["CLAUDE_CODE_SUBPROCESS_ENV_SCRUB"] = "1";
        }

        using var process = new Process { StartInfo = info };
        try { process.Start(); }
        catch (Win32Exception ex) { return new ProcessResult(127, "", $"Cannot start '{exe}': {ex.Message}"); }

        var stdout = process.StandardOutput.ReadToEndAsync(CancellationToken.None);
        var stderr = process.StandardError.ReadToEndAsync(CancellationToken.None);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(timeout ?? TimeSpan.FromMinutes(10));
        try
        {
            try
            {
                if (stdin is not null) await process.StandardInput.WriteAsync(stdin.AsMemory(), limit.Token);
                process.StandardInput.Close();
            }
            catch (IOException) { /* The child exited before reading its input; its exit code tells the story. */ }
            await process.WaitForExitAsync(limit.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            ct.ThrowIfCancellationRequested();
            return new ProcessResult(124, "", $"'{exe}' ran past its time limit and was stopped.");
        }
        return new ProcessResult(process.ExitCode, await stdout, await stderr);
    }
}
