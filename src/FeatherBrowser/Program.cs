using FeatherBrowser.Features.Engine;
using FeatherBrowser.Infrastructure.Diagnostics;

namespace FeatherBrowser;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (CrashMonitor.IsMonitorLaunch(args))
            return CrashMonitor.Run(args);

        int subprocessExitCode = FeatherEngine.RunSubprocessIfRequested(args);
        if (subprocessExitCode >= 0)
            return subprocessExitCode;

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.IsTerminating && e.ExceptionObject is Exception exception)
                CrashMonitor.RecordApplicationFailure("Unhandled application exception", exception);
        };
        var app = new App();
        app.DispatcherUnhandledException += (_, e) =>
            CrashMonitor.RecordApplicationFailure("Unhandled UI exception", e.Exception);
        app.InitializeComponent();
        int exitCode = app.Run();
        if (exitCode == 0)
            CrashMonitor.MarkCleanExit();
        return exitCode;
    }
}
