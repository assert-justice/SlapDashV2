using SlapDashLogger;

namespace SlapDashCli.Phase;

public abstract class SdCliPhase
{
    public abstract string Name{get;}
    public abstract string Usage{get;}
    public abstract bool TryRun(SdCli cli);
    public virtual void LogHelpText()
    {
        Logger.PushLine(Name, ":");
        LogContents();
        Logger.PushLine();
    }
    public abstract void LogContents();
    protected SdLogger Logger;
    protected SdCliPhase(SdLogger? logger = null)
    {
        Logger = logger ?? SdLogger.Logger;
    }
}