namespace SlapDashCli.Phase;

public class SdCliCommandPhase : SdCliPhase
{
    //
    public override string Name => "Commands";
    public override string Usage => "[command]";
    private readonly Dictionary<string, SdCliCommandOld> Commands;
    public SdCliCommandPhase(IEnumerable<SdCliCommandOld> commands)
    {
        Commands = commands.TryGetNonEnumeratedCount(out int count) ? new(count) : new();
        foreach (var item in commands)
        {
            Commands.Add(item.Pattern, item);
        }
    }

    public override void LogContents()
    {
        foreach (var command in Commands.Values)
        {
            command.LogSummary();
        }
    }
    public override bool TryRun(SdCli cli)
    {
        foreach (var (pattern, command) in Commands)
        {
            if(cli.Match(pattern)) return command.TryRun(cli);
        }
        if(cli.TryPeek(out string arg)) return Logger.LogError("'", arg, "' is not a valid command");
        else return Logger.LogError("No matching command found");
    }
}