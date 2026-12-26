using Microsoft.Data.Sqlite;
using ProjectConnection.Storage.Context;

namespace ProjectConnection.Backup.Helpers;

public class DatabaseHelpers
{
    public static async Task BackupDatabase(string path, CancellationToken ct)
    {
        var fullBackupPath = Path.GetFullPath(path);
        
        if (!Directory.Exists(fullBackupPath))
            Directory.CreateDirectory(Path.GetDirectoryName(fullBackupPath)!);
        var srcConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = ProjectConnectionFilePaths.DatabasePath,
            Mode = SqliteOpenMode.ReadWrite
        }.ToString();
        var distConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(fullBackupPath, "Disability.db"),
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();
        
        await using var source = new SqliteConnection(srcConnectionString);
        await source.OpenAsync(ct);
        await using var dist = new SqliteConnection(distConnectionString);
        await dist.OpenAsync(ct);
        
        source.BackupDatabase(dist);
        bool isProtect = false;
        
    }
}
