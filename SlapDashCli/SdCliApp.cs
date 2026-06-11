using SlapDashLogger;

namespace SlapDashCli;

public class SdCliApp
{
    public readonly string Version;
    private readonly SdCliNode Root;
    protected SdLogger Logger;
    public SdCliApp(SdCliNode root, string version, SdLogger? logger = null)
    {
        Root = root;
        Version = version;
        Logger = logger ?? SdLogger.Logger;
    }
    public bool TryRun(string[] args)
    {
        SdCli cli = new(args);
        while (true)
        {
            if (cli.MatchFirst("-v", "--version"))
            {
                Logger.Log(Version);
            }
            else if(!Root.TryRun(cli)) return false;
            if(cli.AtEnd()) return true;
            else if(cli.Match("&&")) continue;
            else return Logger.LogError("Excess arguments found.");
        }
    }
}