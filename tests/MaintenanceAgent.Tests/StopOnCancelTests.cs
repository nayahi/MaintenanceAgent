using System.Diagnostics;
using System.Runtime.InteropServices;
using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

// Stubs stand in for pwsh. They write only inside the test's own directory and end by themselves,
// so a failing test leaves nothing running for long. A "heartbeat" is a line that a program started
// by the stub keeps adding to a file for as long as it is alive.
[Collection(nameof(MaintenanceOrchestratorTests))]
public sealed class StopOnCancelTests : IDisposable
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    // Longer than the pause between two heartbeats.
    private static readonly TimeSpan Silence = TimeSpan.FromSeconds(3);

    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;
    private readonly StringWriter _stderr = new();
    private readonly TextWriter _realStderr = Console.Error;

    // Console is process-wide; this is safe only because this collection runs on its own.
    public StopOnCancelTests() => Console.SetError(_stderr);

    public void Dispose()
    {
        Console.SetError(_realStderr);
        Directory.Delete(_directory, recursive: true);
    }

    private string Heartbeats => Path.Combine(_directory, "heartbeats.txt");

    [Fact]
    public async Task Cancelling_stops_the_program_and_the_programs_it_started()
    {
        using var run = new CancellationTokenSource();
        var scan = new PowerShellRunner(WriteHeartbeatStub(), "unused.ps1").RunScanAsync(ct: run.Token);
        await WrittenAsync(Heartbeats);

        run.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan.WaitAsync(Limit));
        await AssertNoMoreHeartbeatsAsync();
        Assert.Empty(_stderr.ToString());
    }

    [Fact]
    public async Task A_cancelled_run_starts_no_program()
    {
        // Not runnable: an attempt to start it would fail with something other than a cancellation.
        var notAProgram = Path.Combine(_directory, "pwsh.txt");
        File.WriteAllText(notAProgram, "not a program");
        var runner = new PowerShellRunner(notAProgram, "unused.ps1");

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => runner.RunScanAsync(ct: new CancellationToken(canceled: true)));
    }

    [Fact]
    public async Task A_program_left_running_by_a_run_that_was_not_cancelled_is_not_stopped()
    {
        WriteBatch("leftover.cmd", """
            ping -n 4 127.0.0.1 >nul
            echo finished>"%~dp0finished.txt"
            """);
        var stub = WriteStub(
            batch: """
                start "" /b cmd /c "%~dp0leftover.cmd" >nul 2>&1
                echo scanned
                >&2 echo complained
                exit 1
                """,
            shell: """
                ( sleep 3; echo finished > "$dir/finished.txt" ) >/dev/null 2>&1 &
                echo scanned
                echo complained >&2
                exit 1
                """);

        var scan = await new PowerShellRunner(stub, "unused.ps1").RunScanAsync();

        Assert.Equal("scanned" + Environment.NewLine, scan.RawOutput);
        Assert.Equal("complained" + Environment.NewLine, scan.ErrorMessage);
        Assert.False(scan.ScriptSucceeded);
        await WrittenAsync(Path.Combine(_directory, "finished.txt"));
    }

    [Fact]
    public async Task A_program_that_cannot_be_stopped_is_named_and_does_not_hold_up_the_end()
    {
        // The first long wait loses its parent at once, so it is no longer found as a descendant. It
        // holds the output open for longer than the test allows.
        var stub = WriteStub(
            batch: """
                cmd /c start "" /b ping -n 41 127.0.0.1
                echo started>"%~dp0heartbeats.txt"
                ping -n 41 127.0.0.1 >nul
                """,
            shell: """
                ( sleep 40 & )
                echo started > "$dir/heartbeats.txt"
                exec sleep 40
                """);
        using var run = new CancellationTokenSource();
        var scan = new PowerShellRunner(stub, "unused.ps1").RunScanAsync(ct: run.Token);
        await WrittenAsync(Heartbeats);

        run.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan.WaitAsync(Limit));
        var line = Assert.Single(_stderr.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries));
        Assert.Contains(stub, line);
        Assert.Contains("may still be running", line);
    }

    // Only the app gets the Ctrl+C: on Windows the script runs in a console of its own.
    // Never pass --clean, --deep-clean or a task name here (see ProgramTests).
    [Fact]
    public async Task Ctrl_C_stops_the_started_programs_and_exits_with_130()
    {
        var reports = Directory.CreateDirectory(Path.Combine(_directory, "reports")).FullName;
        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true // On Windows this also gives the app its own console.
        };
        psi.ArgumentList.Add(typeof(CliArgs).Assembly.Location);
        psi.Environment["HF_API_KEY"] = "dummy-key";
        psi.Environment["MAINTENANCE_REPORT_DIR"] = reports;
        psi.Environment["MAINTENANCE_PWSH_PATH"] = WriteHeartbeatStub();
        psi.Environment["MAINTENANCE_SCRIPT_PATH"] = Path.Combine(_directory, "unused.ps1");

        using var app = Process.Start(psi)!;
        try
        {
            var stdout = app.StandardOutput.ReadToEndAsync();
            var stderr = app.StandardError.ReadToEndAsync();
            await WrittenAsync(Heartbeats);

            await PressCtrlCAndWaitForExitAsync(app);

            Assert.Equal(130, app.ExitCode);
            // Unhandled, the signal would give 130 too.
            Assert.Contains("Stopped by Ctrl+C.", await stderr);
            Assert.DoesNotContain("timed out", await stdout + await stderr);
            await AssertNoMoreHeartbeatsAsync();
            Assert.Empty(Directory.EnumerateFileSystemEntries(reports));
        }
        finally
        {
            if (!app.HasExited)
                app.Kill(entireProcessTree: true);
        }
    }

    private static async Task PressCtrlCAndWaitForExitAsync(Process app)
    {
        if (!OperatingSystem.IsWindows())
        {
            using var kill = Process.Start("kill", $"-INT {app.Id}");
            await app.WaitForExitAsync().WaitAsync(Limit);
            return;
        }

        // Windows sends Ctrl+C to every process on the sender's console. So join the app's console,
        // and ignore the key here until the app has ended.
        FreeConsole();
        Assert.True(AttachConsole(app.Id), $"AttachConsole failed: {Marshal.GetLastPInvokeError()}");
        SetConsoleCtrlHandler(0, add: true);
        try
        {
            Assert.True(GenerateConsoleCtrlEvent(CtrlCEvent, 0),
                $"GenerateConsoleCtrlEvent failed: {Marshal.GetLastPInvokeError()}");
            await app.WaitForExitAsync().WaitAsync(Limit);
        }
        finally
        {
            FreeConsole();
            SetConsoleCtrlHandler(0, add: false);
        }
    }

    private const uint CtrlCEvent = 0;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool FreeConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AttachConsole(int processId);

    // Without a handler, this turns ignoring Ctrl+C on or off for the calling process.
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleCtrlHandler(nint handler, bool add);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GenerateConsoleCtrlEvent(uint controlEvent, uint processGroupId);

    // Stands in for a script that starts another program and waits for it.
    private string WriteHeartbeatStub()
    {
        WriteBatch("heartbeat.cmd", """
            for /l %%i in (1,1,30) do (echo beat>>"%~dp0heartbeats.txt" & ping -n 2 127.0.0.1 >nul)
            """);
        WriteShell("heartbeat.sh", """
            i=0
            while [ $i -lt 100 ]; do
                echo beat >> "$dir/heartbeats.txt"
                sleep 0.1
                i=$((i+1))
            done
            """);
        return WriteStub(
            batch: """
                cmd /c "%~dp0heartbeat.cmd"
                """,
            shell: """
                "$dir/heartbeat.sh" >/dev/null 2>&1 &
                wait
                """);
    }

    // Returns the variant that this system can run.
    private string WriteStub(string batch, string shell)
    {
        var batchPath = WriteBatch("pwsh.cmd", batch);
        var shellPath = WriteShell("pwsh.sh", shell);
        return OperatingSystem.IsWindows() ? batchPath : shellPath;
    }

    private string WriteBatch(string name, string body)
    {
        var path = Path.Combine(_directory, name);
        File.WriteAllText(path, $"@echo off\n{body}\n".ReplaceLineEndings("\r\n"));
        return path;
    }

    // $dir is the test's directory.
    private string WriteShell(string name, string body)
    {
        var path = Path.Combine(_directory, name);
        File.WriteAllText(path, $"#!/bin/sh\ndir=$(dirname \"$0\")\n{body}\n".ReplaceLineEndings("\n"));
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        return path;
    }

    private static async Task WrittenAsync(string path)
    {
        using var limit = new CancellationTokenSource(Limit);
        while (!File.Exists(path) || new FileInfo(path).Length == 0)
            await Task.Delay(50, limit.Token);
    }

    private async Task AssertNoMoreHeartbeatsAsync()
    {
        var length = new FileInfo(Heartbeats).Length;
        await Task.Delay(Silence);
        Assert.Equal(length, new FileInfo(Heartbeats).Length);
    }
}
