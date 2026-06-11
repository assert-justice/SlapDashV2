using SlapDashCli;
using SlapDashCli.Phase;

namespace SlapDash.Commands.Cs;

public class SdCs : SdCliCommandOld
{
    public override string Name => "C#/dotnet/clr Utils";
    public override string Pattern => "cs";
    public override string Description => "A collection of 'useful' utilities for working with C#, dotnet, and other clr stuff. Btw fuck Microsoft, support BDS.";
    public SdCs():base([new SdCsSln()]){}
    // static SdCs()
    // {
    //     SdRootCommand.AddCommand(new SdCs());
    // }
    // private static readonly List<SdCliCommand> Commands = [];
    // public static void AddCommand(SdCliCommand command)
    // {
    //     Commands.Add(command);
    // }
}