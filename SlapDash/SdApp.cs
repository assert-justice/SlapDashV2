using System.Diagnostics;
using SlapDash.Commands;
using SlapDashCli;

namespace SlapDash;

public static class SdApp
{
    public static readonly SdProcessQueue ProcessQueue = new();
    public static readonly string Version = "0.1.0";
    private static int Main(string[] args)
    {
        SdCliAppOld app = new(new SdRootCommand(), Version);
        return app.TryRun(args) ? 0 : 1;
    }
    // public static void Enqueue(Func<bool> action)
    // {
    //     ProcessQueue.Enqueue(action);
    // }
    // public static void Enqueue(ProcessStartInfo startInfo)
    // {
    //     ProcessQueue.Enqueue(startInfo);
    // }
}