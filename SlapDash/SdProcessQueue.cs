using System.Diagnostics;
using SlapDashLogger;

namespace SlapDash;

public class SdProcessQueue
{
    private readonly Queue<Func<bool>> ProcessQueue = [];
    public void Enqueue(Func<bool> action)
    {
        bool fn()
        {
            return action();
        }
        ProcessQueue.Enqueue(fn);
    }
    public void Enqueue(ProcessStartInfo startInfo)
    {
        bool fn()
        {
            using Process process = new();
            process.StartInfo = startInfo;
            process.Start();
            process.WaitForExit();
            return process.ExitCode == 0;
        }
        ProcessQueue.Enqueue(fn);
    }
    // private bool TryRunProcess(ProcessStartInfo startInfo)
    // {
        
    // }
    public bool TryRun()
    {
        try
        {
            // Process.Start("ls")
            // int exitCode = 0;
            while(ProcessQueue.TryDequeue(out var fn))
            {
                // using Process process = new();
                if (!fn()) return false;
                // process.StartInfo = startInfo;
                // process.Start();
                // process.WaitForExit();
                // exitCode = process.ExitCode;
                // if(exitCode != 0) break;
                // process.StartInfo.FileName = "dotnet";
                // process.StartInfo.Arguments = "status";
                // process.StartInfo.UseShellExecute = false;
                // process.StartInfo.RedirectStandardInput = true;
                // process.ExitCode
                // using StreamReader reader = process.StandardOutput;
                // string data = reader.ReadToEnd();
                // SdLogger.Logger.Log(process.ExitCode);
            }
            ProcessQueue.Clear();
            return true;
        }
        catch(Exception e)
        {
            SdLogger.Logger.LogError(e);
            return true;
        }
    }
}