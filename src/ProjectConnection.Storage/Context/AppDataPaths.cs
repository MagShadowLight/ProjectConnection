namespace ProjectConnection.Storage.Context;

public static class ProjectConnectionFilePaths
{
    private const string ApplicationDirectoryName = "ProjectConnection";
    private static string? _rootDirectory;

    public static string RootDirectory => _rootDirectory ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        ApplicationDirectoryName);

    public static void SetRootDirectory(string rootDirectory) => _rootDirectory = rootDirectory;

    public static string DatabasePath => Path.Combine(RootDirectory, "Data", "Disability.db");

    public static string QueryDirectory => Path.Combine(RootDirectory, "Query");

    public static string ConfigsDirectory => Path.Combine(RootDirectory, "Configs");
    
    public static string PhotoDirectory => Path.Combine(RootDirectory, "Photos");

    public static string GetQueryPath(string fileName) => Path.Combine(QueryDirectory, fileName);
    
    public static string GetPhotoPath(string fileName) => Path.Combine(PhotoDirectory, fileName);
}
