using SlapDashCli;

namespace SlapDash.Commands.Fs;

public class SdFs : SdCliCommandOld
{
    public override string Name => "File system utils.";

    public override string Pattern => "fs";

    public override string Description => "Cross platform file and directory utils go brrr";
    protected override bool TryRunBegin(SdCli cli)
    {
        // return base.TryRunBegin(cli);
        if(!cli.Match("mov")) return false;
        if(!cli.TryNext(out string srcDir)) return false;
        if(!Directory.Exists(srcDir)) return false;
        if(!cli.TryNext(out string destDir)) return false;
        srcDir = Path.GetFullPath(srcDir);
        destDir = Path.GetFullPath(destDir);
        Mov(srcDir, destDir);
        return true;
    }
    private void Mov(string srcDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        foreach (var srcFilepath in Directory.EnumerateFiles(srcDir))
        {
            string filename = Path.GetFileName(srcFilepath);
            string destFilepath = Path.Join(destDir, filename);
            Logger.Log("src filepath: ", srcFilepath);
            Logger.Log("filename: ", filename);
            Logger.Log("dest filepath: ", destFilepath);
            Logger.Log();
            File.Copy(srcFilepath, destFilepath, true);
        }
        foreach (var srcDirPath in Directory.EnumerateDirectories(srcDir))
        {
            string dirName = new DirectoryInfo(srcDirPath).Name;
            string destDirPath = Path.Join(destDir, dirName);
            Logger.Log("dirpath: ", srcDirPath);
            Logger.Log("dirName: ", dirName);
            Logger.Log("destDirPath: ", destDirPath);
            Logger.Log();
            Mov(srcDirPath, destDirPath);
        }
        //
    }
}