namespace SlapDash;

public static class SdOsUtils
{
    public static string OsName{get => Environment.OSVersion.Platform.ToString();}
}