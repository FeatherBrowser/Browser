using System.Diagnostics;
using System.Runtime;
using System.Runtime.InteropServices;

namespace FeatherBrowser.Infrastructure;

internal static class MemoryTrim
{
    [DllImport("psapi.dll", SetLastError = true)]
    private static extern bool EmptyWorkingSet(IntPtr process);

    private static long _lastTicks;

    public static void CompactNow()
    {
        long now = Environment.TickCount64;
        long last = Interlocked.Exchange(ref _lastTicks, now);
        if (now - last < 20_000 && last != 0)
        {
            Interlocked.Exchange(ref _lastTicks, last);
            return;
        }

        try
        {
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            using Process self = Process.GetCurrentProcess();
            EmptyWorkingSet(self.Handle);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            Trace.TraceWarning($"Memory trim skipped: {ex.Message}");
        }
    }
}