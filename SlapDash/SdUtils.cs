using SlapDashLogger;

namespace SlapDash;

public static class SdUtils
{
    private static SdLogger Logger{get => SdLogger.Logger;}
    private static bool CreateDirectory_(string dirpath)
    {
        try
        {
            Directory.CreateDirectory(dirpath);
            return true;
        }
        catch(Exception e)
        {
            Logger.LogError(e);
            return false;
        }
    }
    public static void CreateDirectory(string dirpath)
    {
        SdApp.ProcessQueue.Enqueue(()=>CreateDirectory_(dirpath));
    }
    private static bool SetCurrentDirectory_(string dirpath)
    {
        Logger.Log(Directory.GetCurrentDirectory());
        try
        {
            Directory.SetCurrentDirectory(dirpath);
            return true;
        }
        catch(Exception e)
        {
            Logger.LogError(e);
            return false;
        }
    }
    public static void SetCurrentDirectory(string dirpath)
    {
        SdApp.ProcessQueue.Enqueue(()=>SetCurrentDirectory_(dirpath));
    }
}