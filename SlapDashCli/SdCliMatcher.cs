namespace SlapDashCli;

public readonly struct SdCliMatcher
{
    public Func<string,int> TryMatchFn{get; init;} = (_)=>0;
    public Func<SdCli,bool> TryRunFn{get; init;} = (_)=>true;
    public SdCliMatcher(){}
    // public static 
}