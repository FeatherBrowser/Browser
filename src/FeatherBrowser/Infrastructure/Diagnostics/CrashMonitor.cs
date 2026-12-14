using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace FeatherBrowser.Infrastructure.Diagnostics;

internal static class CrashMonitor
{
    private const string LaunchSwitch = "--type=feather-crash-monitor";
    private const string CleanExit = "clean";
    private const string FailureReported = "reported";

    private static Process? _monitor;
    private static int _reportingFailure;

    public static bool IsMonitorLaunch(string[] args) => args.Length > 0 && args[0] == LaunchSwitch;

    public static void Start()
    {
        try
        {
            using Process browser = Process.GetCurrentProcess();
            var start = new ProcessStartInfo(Path.Join(AppContext.BaseDirectory, "FeatherBrowser.exe"))
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true
            };
            start.ArgumentList.Add(LaunchSwitch);
            start.ArgumentList.Add(browser.Id.ToString(CultureInfo.InvariantCulture));
            start.ArgumentList.Add(browser.StartTime.ToUniversalTime().Ticks.ToString(CultureInfo.InvariantCulture));
            _monitor = Process.Start(start);
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException)
        {
            Trace.TraceWarning($"Could not start the crash monitor: {ex.Message}");
        }
    }

    public static void RecordApplicationFailure(string category, Exception exception)
    {
        if (Interlocked.CompareExchange(ref _reportingFailure, 1, 0) != 0)
            return;

        if (CrashReports.TryWrite(category, exception.ToString(), Environment.ProcessId))
            SendExitStatus(FailureReported);
        else
            Volatile.Write(ref _reportingFailure, 0);
    }

    public static void MarkCleanExit() => SendExitStatus(CleanExit);

    private static void SendExitStatus(string status)
    {
        try
        {
            _monitor?.StandardInput.WriteLine(status);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException)
        {
            Trace.TraceWarning($"Could not notify the crash monitor: {ex.Message}");
        }
    }

    public static int Run(string[] args)
    {
        if (args.Length != 3 || !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out int pid) ||
            !long.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out long startedAt) ||
            !Console.IsInputRedirected)
            return 1;

        try
        {
            using Process browser = Process.GetProcessById(pid);
            _ = browser.SafeHandle;
            if (browser.StartTime.ToUniversalTime().Ticks != startedAt)
                return 1;

            browser.WaitForExit();
            int exitCode = browser.ExitCode;
            string? status = Console.ReadLine();
            if (status == FailureReported || (exitCode == 0 && status == CleanExit))
                return 0;

            string reason = unchecked((uint)exitCode) switch
            {
                0xC0000005 => "Windows reported a memory access violation.",
                0xC00000FD => "Windows reported a stack overflow.",
                0xC0000374 => "Windows detected heap corruption.",
                0xC0000409 => "Windows reported a fail-fast termination.",
                0xE0434352 => "Windows reported an unhandled .NET exception.",
                _ => "Feather exited before completing its normal shutdown. Windows supplied no more specific cause."
            };
            CrashReports.TryWrite(
                "Unexpected browser exit",
                $"Reason: {reason}\nProcess exit code: {exitCode} (0x{exitCode:X8})",
                pid);
            return 0;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception or IOException)
        {
            Trace.TraceWarning($"Could not monitor the browser process: {ex.Message}");
            return 1;
        }
    }
}
