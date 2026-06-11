namespace SlapDashCli.Argument;

public abstract class SdCliArgument
{
    public abstract string Name{get;}
    public abstract string Description{get;}
    public abstract bool Match(SdCli cli);
    public class GenericArg : SdCliArgument
    {
        private readonly string Description_;
        public override string Description => Description_;
        private readonly string Name_;
        public override string Name => Name_;
        private readonly Func<SdCli,bool> MatchFn;
        public GenericArg(string name, string description, Func<SdCli,bool> matchFn)
        {
            Name_ = name;
            Description_ = description;
            MatchFn = matchFn;
        }
        public override bool Match(SdCli cli)
        {
            return MatchFn(cli);
        }
    }
    // private readonly Func<SdCli,bool> TryMatch;
    // public SdCliArgument(string name)
    // {
    //     Name = name;
    // }
}