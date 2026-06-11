using SlapDashLogger;

namespace SlapDashCli;

public class SdCliCommand : SdCliNode
{
    public SdCliCommand(string name, string description, string usageText,IEnumerable<SdCliNode>? children = null, SdLogger? logger = null) : 
        base(name, description, usageText, matchMode: SdCliMatchMode.Mode.All, id: usageText, children, logger: logger)
    {
    }
}