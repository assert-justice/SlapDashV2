namespace SlapDashLogger;

public class SdLoggerContext
{
    public readonly string Separator = " ";
    public readonly string EndLine = "\n";
    public readonly string Indent = "\t";
    public readonly List<object?> LogBuffer = [];
    public SdLoggerContext(){}
    public SdLoggerContext(string separator, string endLine, string indent)
    {
        Separator = separator;
        EndLine = endLine;
        Indent = indent;
    }
}