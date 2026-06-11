using SlapDashLogger;

namespace SlapDashCli;

public class SdCliNode
{
    // The display name of the node.
    public readonly string Id;
    public readonly string Name;
    // A short description of the node's purpose.
    public readonly string Description; //{get => "[No description]";}
    // public virtual string Summary{get => "[No summary]";}
    // Logs the usage text of the node, for use when a parent logs its usage. It should be the main pattern used or a description of its child nodes e.g. '[arguments]'
    public readonly string UsageText; //{get => "[No usage]";}
    public readonly SdCliMatchMode.Mode MatchMode;
    protected List<SdCliNode> Children;
    protected SdCliNode? BestChild{get; private set;}
    protected Func<SdCli,bool>? TryRunFn{get; private set;}
    protected Func<SdCli,bool>? TryPreRunFn{get; private set;}
    // protected List<Func<SdCli,int>> Matchers;
    protected SdLogger Logger{get; private set;}
    public SdCliNode(string name, string description, string usageText, SdCliMatchMode.Mode matchMode, string? id = null, IEnumerable<SdCliNode>? children = null, Func<SdCli,bool>? tryRunFn = null, Func<SdCli,bool>? tryPreRunFn = null, SdLogger? logger = null)
    {
        Id = id ?? Guid.NewGuid().ToString();
        Name = name;
        Description = description;
        UsageText = usageText;
        MatchMode = matchMode;
        Children = children is null ? [] : [..children];
        TryRunFn = tryRunFn;
        TryPreRunFn = tryPreRunFn;
        Logger = logger ?? SdLogger.Logger;
    }
    // public int TryMatch(SdCli cli)
    // {
    //     BestChild = null;
    //     int bestScore = 0;
    //     // Note: This seems bonkers
    //     foreach (var child in Children)
    //     {
    //         int score = child.TryMatch(cli);
    //         if(score > bestScore)
    //         {
    //             bestScore = score;
    //             BestChild = child;
    //         }
    //     }
    //     return bestScore;
    // }
    public bool TryRun(SdCli cli)
    {
        if (cli.MatchFirst(["-h", "--help"]))
        {
            LogHelpText();
            return true;
        }
        if(TryPreRunFn is not null && !TryPreRunFn(cli)) return false;
        if(BestChild is not null && !BestChild.TryRun(cli)) return false;
        if(TryRunFn is not null && !TryRunFn(cli)) return false;
        return true;
    }
    protected void AddChild(SdCliNode child)
    {
        Children.Add(child);
    }
    // Logs the usage text of the node, for use when a parent logs its usage
    // protected virtual void LogUsage(){}
    // A summary of the node, for use when listed as child in log help text.
    protected virtual void LogSummary()
    {
        Logger.PushIndent(1);
        Logger.PushLog(UsageText, "|");
        Logger.PushLine(Description);
    }
    public virtual void LogHelpText()
    {
        Logger.PushLine(Name);
        Logger.PushLine();
        Logger.PushLog("Using:");
        Logger.PushLog(UsageText);
        foreach (var child in Children)
        {
            Logger.PushLog(child.UsageText);
        }
        Logger.PushLine();
        Logger.PushLine();
        foreach (var child in Children)
        {
            child.LogSummary();
        }
    }
}