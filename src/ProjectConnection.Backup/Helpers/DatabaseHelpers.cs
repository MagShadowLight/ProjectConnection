using System.IO.Compression;
using Microsoft.Data.Sqlite;
using ProjectConnection.Storage.Context;

namespace ProjectConnection.Backup.Helpers;

public class DatabaseHelpers
{
    private static readonly string[] RequiredTables =
    [
        "ButtonActions", "ButtonAppearances", "ButtonGeometries", "ButtonPlacements",
        "Buttons", "DraftRecoveryMetadata", "EditDrafts", "Pages", "PhotoReferences",
        "Profile", "ProfileSettings", "RecordReferences", "VersionedEdits"
    ];
    
    public static async Task BackupDatabase(string srcpath, string dirpath, CancellationToken ct)
    {
        var fullSrcBackupPath = Path.GetFullPath(srcpath);
        var fullDirBackupPath = Path.GetFullPath(dirpath);
        
        if (!Directory.Exists(fullSrcBackupPath))
            Directory.CreateDirectory(Path.GetDirectoryName(fullSrcBackupPath)!);
        if (!Directory.Exists(fullDirBackupPath))
            Directory.CreateDirectory(Path.GetDirectoryName(fullDirBackupPath)!);
        var srcConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullSrcBackupPath,
            Mode = SqliteOpenMode.ReadWrite
        }.ToString();
        var distConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullDirBackupPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();
        
        await using var source = new SqliteConnection(srcConnectionString);
        await source.OpenAsync(ct);
        await using var dist = new SqliteConnection(distConnectionString);
        await dist.OpenAsync(ct);
        
        source.BackupDatabase(dist);
    }

    public static async Task ValidateAsync(ZipArchive archive, bool isEncrypt, string password,
        CancellationToken ct = default)
    {
        var entry = archive.Entries.FirstOrDefault(x => x.Name == "Disability.db");
        var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

        try
        {
            await ExtractAsync(entry, tempPath, isEncrypt, password, ct);
            await CheckDatabaseAsync(tempPath, ct);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }

     internal static async Task CheckDatabaseAsync(string path, CancellationToken ct)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };
        
        await using var connection = new SqliteConnection(builder.ToString());
        try
        {
            await connection.OpenAsync(ct);

            await CheckIntegrityAsync(connection, ct);
            await CheckForeignKeysAsync(connection, ct);
            await CheckTablesAsync(connection, ct);
            await connection.CloseAsync();
        }
        catch (SqliteException ex)
        {
            await connection.CloseAsync();
            throw new InvalidDataException("Invalid database", ex);
        }
    }

    private static async Task ExtractAsync(ZipArchiveEntry entry, string path, bool isEncrypt, string password, CancellationToken ct)
    {
        await using var source = await (isEncrypt
            ? entry.OpenAsync(password, ct)
            : entry.OpenAsync(ct));
        await using var target = File.Create(path);
        await source.CopyToAsync(target, ct);
    }

    private static async Task CheckIntegrityAsync(SqliteConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA integrity_check;";

        if (await command.ExecuteScalarAsync(ct) is not "ok")
            throw new InvalidDataException("This backup contains corrupted database.");
    }

    private static async Task CheckForeignKeysAsync(SqliteConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_key_check;";
        await using var reader = await command.ExecuteReaderAsync(ct);

        if (await reader.ReadAsync(ct))
            throw new InvalidDataException("This backup contains invalid database.");
    }

    private static async Task CheckTablesAsync(SqliteConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table';";
        await using var reader = await command.ExecuteReaderAsync(ct);

        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadAsync(ct))
            found.Add(reader.GetString(0));

        var missing = RequiredTables.Where(t => !found.Contains(t)).ToArray();
        if (missing.Length > 0)
            throw new InvalidDataException($"This backup contains invalid database.");
    }
}
