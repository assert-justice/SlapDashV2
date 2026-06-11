using SlapDashCli.Option;
using SlapDashCli.Phase;
using SlapDashLogger;

namespace SlapDashCli;

public abstract class SdCliCommandOld
{
    public abstract string Name{get;}
    public abstract string Pattern{get;}
    public abstract string Description{get;}
    // public bool HasSubcommands{get => Subcommands.Count > 0;}
    // public bool HasOptions{get => Subcommands.Count > 0;}
    // public abstract string HelpText{get;}
    // private readonly Dictionary<string, SdCliCommand> Subcommands;
    // private readonly Dictionary<string, SdCliOption> Options;
    private readonly List<SdCliPhase> Phases;
    protected SdLogger Logger;
    protected SdCliCommandOld(SdLogger? logger = null)
    {
        Phases = [];
        Logger = logger ?? SdLogger.Logger;
    }
    protected SdCliCommandOld(IEnumerable<SdCliPhase> phases, SdLogger? logger = null)
    {
        Phases = [..phases];
        Logger = logger ?? SdLogger.Logger;
    }
    protected SdCliCommandOld(SdCliPhase phase, SdLogger? logger = null)
    {
        Phases = [phase];
        Logger = logger ?? SdLogger.Logger;
    }
    protected SdCliCommandOld(IEnumerable<SdCliCommandOld> commands, SdLogger? logger = null)
    {
        Phases = [new SdCliCommandPhase(commands)];
        Logger = logger ?? SdLogger.Logger;
    }
    protected SdCliCommandOld(IEnumerable<SdCliOption> options, SdLogger? logger = null)
    {
        Phases = [new SdCliOptionPhase(options)];
        Logger = logger ?? SdLogger.Logger;
    }
    protected void AddPhase(SdCliPhase phase)
    {
        Phases.Add(phase);
    }
    // protected SdCliCommand(IEnumerable<SdCliCommand>? subCommands = null, IEnumerable<SdCliOption>? options = null)
    // {
    //     if(subCommands is not null)
    //     {
    //         Subcommands = subCommands.TryGetNonEnumeratedCount(out int count) ? new(count) :  [];
    //         foreach (var item in subCommands)
    //         {
    //             Subcommands.Add(item.Pattern, item);
    //         }
    //     }
    //     else Subcommands = [];
    //     if(options is not null)
    //     {
    //         Options = options.TryGetNonEnumeratedCount(out int count) ? new(count) :  [];
    //         foreach (var option in options)
    //         {
    //             Options.Add(option.Pattern, option);
    //         }
    //     }
    //     else Options = [];
    //     Logger = SdLogger.Logger;
    // }
    // protected bool HasSubcommands()
    // {
    //     return Subcommands.Count > 0;
    // }
    public virtual void LogSummary()
    {
        Logger.PushIndent(1);
        Logger.PushLog(Pattern, "|");
        Logger.PushLine(Description);
    }
    public virtual void LogUsage()
    {
        Logger.BeginLog("Usage:");
        Logger.PushLog(Pattern);
        foreach (var phase in Phases)
        {
            Logger.PushLog(phase.Usage);
        }
        Logger.PushLine();
        // if()
    }
    public virtual void LogHelpText()
    {
        // Logger.BeginLog("Help text for");
        // Logger.PushLine(Name);
        Logger.BeginLog();
        LogUsage();
        Logger.PushLine();
        Logger.PushLine(Description);
        Logger.PushLine();
        foreach (var phase in Phases)
        {
            phase.LogHelpText();
        }
        // if(Subcommands.Count > 0)
        // {
        //     Logger.PushLine("Subcommands:");
        //     foreach (var command in Subcommands.Values)
        //     {
        //         // Logger.PushLine(command.Name, ": ", command.Description);
        //         command.LogSummary();
        //     }
        // }
        // if(Options.Count > 0)
        // {
        //     Logger.PushLine("Options:");
        // }
        Logger.CommitLog();
    }
    // private bool HandleOptions(SdCli cli)
    // {
    //     HashSet<string> usedOptions = [];
    //     while (true)
    //     {
    //         foreach (var (optionPattern,option) in Options)
    //         {
    //             if(!cli.Match(optionPattern)) continue;
    //             if(usedOptions.Contains(optionPattern)) return Logger.LogError("Option '", optionPattern, "' appeared more than once.");
    //             usedOptions.Add(optionPattern);
    //             option.TryRun(cli);
    //         }
    //         break;
    //     }
    //     return true;
    // }
    public bool TryRun(SdCli cli)
    {
        if (cli.MatchFirst("-h", "--help"))
        {
            LogHelpText();
            return true;
        }
        if(!TryRunBegin(cli)) return false;
        foreach (var phase in Phases)
        {
            if(!phase.TryRun(cli)) return false;
        }
        if(!TryRunEnd(cli)) return false;
        // if(!TryPreRun(cli)) return false;
        // foreach (var (key,value) in Subcommands)
        // {
        //     if(cli.Match(key)) return value.TryRun(cli);
        // }
        // if(!TryRunBegin(cli)) return false;
        // if(!HandleOptions(cli)) return false;
        // if(!TryRunEnd(cli)) return false;
        if(cli.AtEnd()) return true;
        // // Logger.Log("idx ", cli.ArgIdx, ", len ", cli.Length, " at end ", cli.AtEnd());
        Logger.BeginLog("Expected end of arguments, found '");
        string[] args = [..cli.GetRemaining()];
        Logger.PushLog(args[0], "'");
        if(args.Length == 1) Logger.PushLog(".");
        else Logger.PushLog(" and ", args.Length - 1, " more.");
        return Logger.CommitError();
    }
    // protected virtual bool TryPreRun(SdCli cli)
    // {
    //     return true;
    // }
    protected virtual bool TryRunBegin(SdCli cli)
    {
        return true;
    }
    protected virtual bool TryRunEnd(SdCli cli)
    {
        return true;
    }
}