using SlapDashCli.Option;

namespace SlapDashCli.Phase;

public class SdCliOptionPhase : SdCliPhase
{
    public override string Name => Options.Count > 1 ? "Options" : "Option";

    public override string Usage => Options.Count > 1 ? "[options]" : "[option]";
    private readonly Dictionary<string, SdCliOption> Options;
    public SdCliOptionPhase(IEnumerable<SdCliOption> options)
    {
        Options = options.TryGetNonEnumeratedCount(out int count) ? new(count) :  new();
        foreach (var option in options)
        {
            Options.Add(option.Pattern, option);
        }
    }

    public override void LogContents()
    {
        // throw new NotImplementedException();
        foreach (var item in Options.Values)
        {
            Logger.PushLog(item.Pattern);
            Logger.PushLog(item.Arguments, "|");
            Logger.PushLine(item.Description);
        }
    }

    public override bool TryRun(SdCli cli)
    {
        HashSet<string> usedOptions = [];
        while (true)
        {
            foreach (var (optionPattern,option) in Options)
            {
                if(!cli.Match(optionPattern)) continue;
                if(usedOptions.Contains(optionPattern)) return Logger.LogError("Option '", optionPattern, "' appeared more than once.");
                usedOptions.Add(optionPattern);
                return option.Match(cli);
            }
            break;
        }
        return true;
    }
}