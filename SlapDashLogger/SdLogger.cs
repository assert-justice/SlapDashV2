using System.Text;

namespace SlapDashLogger;

public class SdLogger
{
    public static SdLogger Logger{get; private set;} = new();
    public static void SetLogger(SdLogger logger)
    {
        Logger = logger;
    }
    // public string Separator{get; set;} = "";
    public string Separator{get => Context.Separator;}
    public string EndLine{get => Context.EndLine;}
    public string Indent{get => Context.Indent;}
    private List<object?> LogBuffer{get => Context.LogBuffer;}
    private readonly Stack<SdLoggerContext> ContextStack = [];
    private readonly StringBuilder Sb = new();
    private SdLoggerContext Context
    {
        get
        {
            if(!ContextStack.TryPeek(out var context))
            {
                context = new();
                ContextStack.Push(context);
            }
            return context;
        }
    }
    // private readonly Stack<int> LogStack = [];
    public virtual void Write(object? arg)
    {
        // for (int idx = 0; idx < indent; idx++)
        // {
        //     Console.Write('\t');
        // }
        Console.Write(ArgToString(arg));
        if(arg is null) Console.Write("null");
        else Console.Write(arg.ToString());
    }
    protected virtual string ArgToString(object? arg)
    {
        return arg?.ToString() ?? "null";
    }
    // public virtual void WriteLine(object? arg, int indent = 0)
    // {
    //     Write(arg, indent);
    //     Write(EndLine);
    // }
    public virtual void PushContext(SdLoggerContext context)
    {
        ContextStack.Push(context);
    }
    // public virtual void PushContext(SdLoggerContext context, object?[] args)
    // {
    //     PushContext(context);
    //     PushLog(args);
    // }
    public virtual void BeginLog(params object?[] args)
    {
        // LogStack.Push(LogBuffer.Count);
        PushContext(new());
        // LogBuffer.Clear();
        PushLog(args);
    }
    public virtual void PushLog(params object?[] args)
    {
        if(args.Length == 0) return;
        foreach (var arg in args)
        {
            LogBuffer.Add(arg);
        }
        LogBuffer.Add(Separator);
    }
    public virtual void PushLine(params object?[] args)
    {
        foreach (var arg in args)
        {
            LogBuffer.Add(arg);
        }
        LogBuffer.Add(EndLine);
    }
    public virtual void PushIndent(int depth)
    {
        Sb.Clear();
        for (int idx = 0; idx < depth; idx++)
        {
            Sb.Append(Indent);
        }
        LogBuffer.Add(Sb.ToString());
    }
    public virtual int Trim()
    {
        int startCount = LogBuffer.Count;
        while(TryPeek(out string arg))
        {
            if(arg == Separator || arg == EndLine) TryPop(out _);
            else break;
        }
        return LogBuffer.Count - startCount;
    }
    public virtual int TrimSeparators()
    {
        int startCount = LogBuffer.Count;
        while(TryPeek(out string arg))
        {
            if(arg == Separator) TryPop(out _);
            else break;
        }
        return LogBuffer.Count - startCount;
    }
    public virtual int TrimEndLines()
    {
        int startCount = LogBuffer.Count;
        while(TryPeek(out string arg))
        {
            if(arg == EndLine) TryPop(out _);
            else break;
        }
        return LogBuffer.Count - startCount;
    }
    public virtual bool TryPeek(out string value)
    {
        value = string.Empty;
        if(LogBuffer.Count == 0) return false;
        value = ArgToString(LogBuffer[^1]);
        return true;
    }
    public virtual bool TryPop(out string value)
    {
        if(!TryPeek(out value)) return false;
        LogBuffer.RemoveAt(LogBuffer.Count-1);
        return true;
    }
    public virtual void CommitLog(params object?[] args)
    {
        PushLog(args);
        foreach (var item in LogBuffer)
        {
            Write(item);
        }
        Write(EndLine);
        // if(LogBuffer.Count > 0)
        // {
        //     Write(LogBuffer[0]);
        //     for (int idx = 1; idx < LogBuffer.Count; idx++)
        //     {
        //         Write(Separator);
        //         Write(LogBuffer[idx]);
        //     }
        //     Write(EndLine);
        // }
        ContextStack.TryPop(out _);
        // if(!LogStack.TryPop(out int start)) start = 0;
        // if(LogBuffer.Count - start <= 0) return;
        // Write(LogBuffer[start]);
        // for (int idx = start + 1; idx < LogBuffer.Count; idx++)
        // {
        //     Write(Separator);
        //     Write(LogBuffer[idx]);
        // }
        // Write(EndLine);
        // LogBuffer.RemoveRange(start, LogBuffer.Count - start);
        // LogBuffer.Clear();
    }
    public virtual void CommitWarning(params object?[] args)
    {
        Write("WARNING: ");
        CommitLog(args);
    }
    public virtual bool CommitError(params object?[] args)
    {
        Write("ERROR: ");
        CommitLog(args);
        return false;
    }
    public virtual void Log(params object?[] args)
    {
        BeginLog(args);
        CommitLog();
    }
    public virtual void LogWarning(params object?[] args)
    {
        BeginLog(args);
        CommitWarning();
    }
    public virtual bool LogError(params object?[] args)
    {
        BeginLog(args);
        CommitError();
        return false;
    }
}
