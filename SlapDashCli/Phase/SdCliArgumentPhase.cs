using SlapDashCli.Argument;
using SlapDashLogger;

namespace SlapDashCli.Phase;

public class SdCliArgumentPhase : SdCliPhase
{
    //
    public override string Name => Arguments.Length > 1 ? "Arguments" : "Argument";

    public override string Usage => Arguments.Length > 1 ? "[arguments]" : "[argument]";
    private readonly SdCliArgument[] Arguments;
    public SdCliArgumentPhase(IEnumerable<SdCliArgument> arguments, SdLogger? logger = null): base(logger)
    {
        Arguments = [..arguments];
    }

    public override void LogContents()
    {
        // throw new NotImplementedException();
        foreach (var arg in Arguments)
        {
            Logger.PushLog(arg.Name, "|");
            Logger.PushLine(arg.Description);
        }
    }

    public override bool TryRun(SdCli cli)
    {
        // throw new NotImplementedException();
        foreach (var item in Arguments)
        {
            if(!item.Match(cli)) return false;
        }
        return true;
    }
}