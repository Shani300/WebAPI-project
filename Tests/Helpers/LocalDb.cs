using Microsoft.Win32;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Checks whether SQL Server LocalDB is installed on this computer.
/// It reads the registry and does not open a connection: that is fast, and if LocalDB is installed
/// but broken, the tests fail instead of being skipped.
/// </summary>
public static class LocalDb
{
    private const string InstalledVersionsKey = @"SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions";

    public static bool IsInstalled { get; } = CheckInstalled();

    private static bool CheckInstalled()
    {
        if (!OperatingSystem.IsWindows())
            return false;
        using RegistryKey? versions = Registry.LocalMachine.OpenSubKey(InstalledVersionsKey);
        return versions?.SubKeyCount > 0;
    }
}

/// <summary>
/// A [Fact] that needs LocalDB. Without it the test is reported as skipped, not as passed or failed.
/// </summary>
public sealed class LocalDbFactAttribute : FactAttribute
{
    public LocalDbFactAttribute()
    {
        if (!LocalDb.IsInstalled)
            Skip = "SQL Server LocalDB is not installed on this computer.";
    }
}
