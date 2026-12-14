using System.IO;

namespace AdiFindInFiles.Classes;

public static class AppPaths
{
    public static string DataFolder { get; } = Resolve();

    private static string Resolve()
    {
        string sBase = AppContext.BaseDirectory;

        // portable.txt next to the exe switches to portable mode
        if (File.Exists(Path.Combine(sBase, "portable.txt")))
        {
            string sLocal = Path.Combine(sBase, "Data");
            try
            {
                Directory.CreateDirectory(sLocal);

                // Check that the folder is writable
                string sTest = Path.Combine(sLocal, ".write");
                File.WriteAllText(sTest, "");
                File.Delete(sTest);

                return sLocal;
            }
            catch (Exception)
            {
                // Not writable: use AppData instead
            }
        }

        string sAppData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AdiFindInFiles");
        Directory.CreateDirectory(sAppData);
        return sAppData;
    }
}