namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;

public static class FileUtility
{
    public static string GetProjectRoot()
    {
        return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..",".."));
    }

    public static void CreateFolderIfNotExists(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }
}