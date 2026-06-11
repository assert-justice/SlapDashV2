using SlapDashLogger;

namespace SlapDashCli;

public class SdCli
{
    private readonly string[] Args;
    private readonly Dictionary<string, object?> Data = [];
    public int ArgIdx{get; private set;}
    public int Length{get => Args.Length;}
    protected SdLogger Logger;

    public SdCli(string[] args)
    {
        Args = args;
        Logger = SdLogger.Logger;
    }
    public void SetValue(string key, object? value)
    {
        Data[key] = value;
    }
    public bool TryGetValue<T>(string key, out T value)
    {
        value = default!;
        if(!Data.TryGetValue(key, out var val)) return false;
        if(val is not T outVal) return false;
        value = outVal;
        return true;
    }
    public bool AtEnd()
    {
        return ArgIdx >= Args.Length;
    }
    public bool TryPeek(out string arg)
    {
        arg = string.Empty;
        if(AtEnd()) return false;
        arg = Args[ArgIdx];
        return true;
    }
    public bool TryNext(out string arg)
    {
        if(!TryPeek(out arg)) return false;
        Advance();
        return true;
    }
    public void Advance()
    {
        if(!AtEnd()) ArgIdx++;
    }
    public bool Match(string pattern)
    {
        if(!TryPeek(out string arg)) return false;
        if(arg != pattern) return false;
        Advance();
        return true;
    }
    public bool Match<T>(out T value, IFormatProvider? formatProvider = null) where T: IParsable<T>
    {
        value = default!;
        if(!TryPeek(out string arg)) return false;
        return T.TryParse(arg, formatProvider, out value!);
    }
    public bool MatchFirst(out string pattern, params string[] patterns)
    {
        pattern = string.Empty;
        foreach (var pat in patterns)
        {
            if(!Match(pat)) continue;
            pattern = pat;
            return true;
        }
        return false;
    }
    public bool MatchFirst(params string[] patterns)
    {
        return MatchFirst(out _, patterns);
    }
    // public bool MatchExtantFile(out string filepath)
    // {
    //     if(!TryPeek(out filepath)) return false;
    //     if(!File.Exists(filepath)) return false;
    //     Advance();
    //     return true;
    // }
    // public bool MatchNonExtantFile(out string filepath)
    // {
    //     if(!TryPeek(out filepath)) return false;
    //     if(File.Exists(filepath)) return false;
    //     Advance();
    //     return true;
    // }
    // public bool ExpectExtantFile(out string filepath, string parameterName)
    // {
    //     if(!TryPeek(out filepath)) return LogBadArgType(parameterName, "filepath");
    //     if(!File.Exists(filepath)) return Logger.LogError("No file at '", filepath, "' exists");
    //     Advance();
    //     return true;
    // }
    // public bool ExpectNonExtantFile(out string filepath, string parameterName)
    // {
    //     if(!TryPeek(out filepath)) return LogBadArgType(parameterName, "filepath");
    //     if(!File.Exists(filepath)) return Logger.LogError("No file at '", filepath, "' exists");
    //     Advance();
    //     return true;
    // }
    // public bool MatchExtantDir(out string dirpath)
    // {
    //     if(!TryPeek(out dirpath)) return false;
    //     if(!Directory.Exists(dirpath)) return false;
    //     Advance();
    //     return true;
    // }
    public IEnumerable<string> GetRemaining()
    {
        for(int idx = ArgIdx; idx < Args.Length; idx++)
        {
            yield return Args[idx];
        }
    }
    public void DrainRemaining()
    {
        ArgIdx = Args.Length;
    }
    public bool LogBadArgType(string parameterName, string expectedType)
    {
        if(TryPeek(out string arg))
        {
            return Logger.LogError("Parameter '", parameterName, "' expects an argument of type ", expectedType, " but found '", arg, "'");
        }
        else
        {
            return Logger.LogError("Missing argument. Expected ", expectedType);
        }
    }
}
