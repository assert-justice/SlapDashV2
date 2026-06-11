using SlapDashLogger;

namespace SlapDashCli;

public class SdCliAppOld
{
    public readonly string Version;
    private readonly SdCliCommandOld RootCommand;
    protected SdLogger Logger;
    public SdCliAppOld(SdCliCommandOld rootCommand, string version, SdLogger? logger = null)
    {
        RootCommand = rootCommand;
        Version = version;
        Logger = logger ?? SdLogger.Logger;
    }
    // public ErisLogger Logger{get; set;} = new();
    public bool TryRun(string[] args)
    {
        SdCli cli = new(args);
        if (cli.MatchFirst("-v", "--version"))
        {
            Logger.Log(Version);
            return true;
        }
        return RootCommand.TryRun(cli);
    }
}