using Microsoft.Win32;

namespace AdiFindInFiles.Classes;

public class ShellIntegration
{
    // Right click on a folder, and right click on the empty area inside a folder
    private const string KeyFolder = @"Software\Classes\Directory\shell\AdiFindInFiles";
    private const string KeyBackground = @"Software\Classes\Directory\Background\shell\AdiFindInFiles";

    public static bool IsRegistered()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(KeyFolder);
        return key != null;
    }

    public static void Register()
    {
        string sExe = Environment.ProcessPath!;
        Write(KeyFolder, sExe, "%1");
        Write(KeyBackground, sExe, "%V");
    }

    public static void Unregister()
    {
        Registry.CurrentUser.DeleteSubKeyTree(KeyFolder, false);
        Registry.CurrentUser.DeleteSubKeyTree(KeyBackground, false);
    }

    private static void Write(string sKey, string sExe, string sPlaceholder)
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(sKey);
        key.SetValue("", "Search here with AdiFindInFiles");
        key.SetValue("Icon", sExe);

        using RegistryKey cmd = key.CreateSubKey("command");
        cmd.SetValue("", $"\"{sExe}\" \"{sPlaceholder}\"");
    }
}