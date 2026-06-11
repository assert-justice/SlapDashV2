namespace SlapDashCli;

public static class SdCliMatchMode
{
    public enum Mode
    {
        Default = 0,
        Some = 1, // Must match at least one child. If Linear (i.e. mode & NonLinear == 0) 
        All = 3, // Must match all children. If nonlinear the order of the children doesn't matter. Note this overwrites 'Some'.
        Nonlinear = 4, // The children must match in order
        AllowDuplicates = 5, // Allow a child to be used multiple times. Note this overwrites 'Nonlinear'
    }
    public const Mode CommandMatchMode = Mode.All;
    public const Mode OptionPhaseMatchMode = Mode.Nonlinear;
    public static bool IsLinear(Mode matchMode)
    {
        return (matchMode & Mode.Nonlinear) == 0;
    }
    public static bool MatchSome(Mode matchMode)
    {
        return (matchMode & Mode.Some) == Mode.Some;
    }
    public static bool MatchAll(Mode matchMode)
    {
        return (matchMode & Mode.All) == Mode.All;
    }
}