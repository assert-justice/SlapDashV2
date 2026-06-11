namespace SlapDashCli.Option;

public abstract class SdCliOption
{
    // public abstract string Name{get;}
    public abstract string Pattern{get;}
    public abstract string Arguments{get;}
    public abstract string Description{get;}
    public abstract bool Match(SdCli cli);
    // public 
    public class GenericOption : SdCliOption
    {
        private string Pattern_;
        public override string Pattern => Pattern_;
        private string Description_;
        public override string Description => Description_;
        private string Arguments_;
        public override string Arguments => Arguments_;
        private Func<SdCli,bool> MatchFn;
        public GenericOption(string pattern, string arguments, string description, Func<SdCli,bool> matchFn)
        {
            Pattern_ = pattern;
            Arguments_ = arguments;
            Description_ = description;
            MatchFn = matchFn;
        }
        public override bool Match(SdCli cli)
        {
            return MatchFn(cli);
        }
    }
}