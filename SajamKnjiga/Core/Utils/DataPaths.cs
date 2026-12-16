namespace SajamKnjiga.Core.Utils;

public static class DataPaths
{
    private const string NazivFolderaPodataka = "Data";
    private static readonly Lazy<string> _folderPodataka = new Lazy<string>(OdrediFolderPodataka);
    public static string DataFolder => _folderPodataka.Value;

    public static string GetFilePath(string fileName)
    {
        return DataFolder + Path.DirectorySeparatorChar + fileName;
    }

    private static string OdrediFolderPodataka()
    {
        DirectoryInfo pocetni = new DirectoryInfo(AppContext.BaseDirectory);
        string koren = NadjiKorenResenja(pocetni)
                       ?? AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);

        string folder = koren + Path.DirectorySeparatorChar + NazivFolderaPodataka;
        Directory.CreateDirectory(folder);
        return folder;
    }
    private static string? NadjiKorenResenja(DirectoryInfo? folder)
    {
        if (folder == null)
        {
            return null;
        }
        if (folder.GetFiles("*.sln").Length > 0)
        {
            return folder.FullName;
        }
        return NadjiKorenResenja(folder.Parent);
    }
}
