using System.Diagnostics;
using System.Globalization;
using System.IO;
using FeatherBrowser.Infrastructure.Resources;

namespace FeatherBrowser.Infrastructure.Diagnostics;

internal static class CrashReports
{
    public static void RecordRendererFailure(string reason, int errorCode)
    {
        _ = Task.Run(() => TryWrite(
            "Chromium renderer terminated",
            $"Reason: {reason}\nRenderer exit code: {errorCode} (0x{errorCode:X8})",
            Environment.ProcessId));
    }

    public static bool TryWrite(string category, string details, int browserProcessId)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        try
        {
            string directory = Path.Join(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FeatherBrowser", "crash");
            Directory.CreateDirectory(directory);

            string text = $"""
                {AppInfo.DisplayName}
                Time (UTC): {now:O}
                Browser process ID: {browserProcessId}
                Event: {category}

                {details}
                """;

            for (DateTimeOffset fileTime = now; ; fileTime = fileTime.AddTicks(1))
            {
                string fileName = fileTime.ToString("yyyy-MM-dd_HH-mm-ss.fffffff'Z'", CultureInfo.InvariantCulture) + ".txt";
                string path = Path.Join(directory, fileName);
                FileStream file;
                try
                {
                    file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
                }
                catch (IOException) when (File.Exists(path))
                {
                    continue;
                }

                using (file)
                using (var writer = new StreamWriter(file))
                    writer.WriteLine(text);
                return true;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"Could not write a crash report: {ex.Message}");
            return false;
        }
    }
}
