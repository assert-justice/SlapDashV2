using SlapDash.Commands.Cs;
using SlapDash.Commands.Fs;
using SlapDashCli;
using SlapDashCli.Phase;

namespace SlapDash.Commands;

public class SdRootCommand : SdCliCommandOld
{
    public override string Name => "SlapDash";
    public override string Pattern => "";

    public override string Description => "A cli utility package that lives up to its name.";

    // public override string HelpText => "May the fates be kind to you.";
    public SdRootCommand(): base([new SdCs(), new SdFs()]){}
    // private static readonly List<SdCliCommand> Commands = [];
    // public static void AddCommand(SdCliCommand command)
    // {
    //     Commands.Add(command);
    // }
}