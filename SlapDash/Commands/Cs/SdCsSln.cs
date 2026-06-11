using System.Diagnostics;
using SlapDashCli;
using SlapDashCli.Argument;
using SlapDashCli.Option;
using SlapDashCli.Phase;
using SlapDashLogger;

namespace SlapDash.Commands.Cs;

public class SdCsSln : SdCliCommandOld
{
    public SdCsSln() : base([new Add()]){}

    public override string Name => "Dotnet Sln Stuff";
    public override string Pattern => "sln";
    public override string Description => "Sparks joy, is the main thing.";
    // public override string HelpText => "Help! I'm stuck in a help text factory!";
    private class Add : SdCliCommandOld
    {
        public Add(SdLogger? logger = null) : base(logger)
        {
            SdCliArgument.GenericArg dirPathArg = new("[DIR]", "The path to the project directory to create, relative to the solution file.", MatchProjectDir);
            SdCliArgument.GenericArg templateArg = new("<template-name>", "The name of the template to use.", MatchTemplate);
            SdCliOption.GenericOption slnDirOption = new("--sln", "[DIR]", "The solution directory", MatchSlnDir);
            SdCliOption.GenericOption forceOption = new("--force", "", "Write to project directory, even if it exists. Probably not a good idea but what do I know, I'm a cli app.", (_)=>{Force=true;return true;});
             
            AddPhase(new SdCliArgumentPhase([dirPathArg, templateArg]));
            AddPhase(new SdCliOptionPhase([slnDirOption, forceOption]));
        }

        public override string Name => "Add new project";
        public override string Pattern => "add";
        public override string Description => "Adds a new project in the given directory.";
        private string ProjectDirPath = string.Empty;
        private string TemplateName = string.Empty;
        private string SlnDirPath = string.Empty;
        private bool Force = false;
        private bool MatchProjectDir(SdCli cli)
        {
            if(!cli.TryNext(out string dirpath)) return Logger.LogError("missing project directory argument.");
            // if(Directory.Exists(dirpath)) return Logger.LogError("project directory path already exists.");
            ProjectDirPath = dirpath;
            return true;
        }
        private bool MatchTemplate(SdCli cli)
        {
            if(!cli.TryNext(out string templateName)) return Logger.LogError("missing template argument.");
            TemplateName = templateName;
            return true;
        }
        private bool MatchSlnDir(SdCli cli)
        {
            if(!cli.TryNext(out string dirpath)) return Logger.LogError("missing solution directory argument.");
            SlnDirPath = dirpath;
            return true;
        }
        protected override bool TryRunBegin(SdCli cli)
        {
            SlnDirPath = Directory.GetCurrentDirectory();
            Force = false;
            return true;
        }
        protected override bool TryRunEnd(SdCli cli)
        {
            // Dispatch processes
            string startDir = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(SlnDirPath);
            if(!Force && Directory.Exists(ProjectDirPath)) return Logger.LogError("project directory path already exists. You can use the --force option to force it to create a project there anyway.");
            // SdUtils.SetCurrentDirectory(SlnDirPath);
            SdUtils.CreateDirectory(ProjectDirPath);
            SdUtils.SetCurrentDirectory(ProjectDirPath);
            SdApp.ProcessQueue.Enqueue(new ProcessStartInfo(){FileName = "dotnet", Arguments = $"new {TemplateName}"});
            SdUtils.SetCurrentDirectory(SlnDirPath);
            SdApp.ProcessQueue.Enqueue(new ProcessStartInfo(){FileName = "dotnet", Arguments = $"sln add {ProjectDirPath}"});
            // Note: I don't know if this is needed.
            SdUtils.SetCurrentDirectory(startDir);
            return SdApp.ProcessQueue.TryRun();
        }
    }
    // static SdCsSln()
    // {
    //     SdCs.AddCommand(new SdCsSln());
    // }
}