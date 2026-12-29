using System.IO.Compression;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using ProjectConnection.Backup.Services;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Tests;

public class LocalBackupServiceTests
{
    private static readonly string[] RequiredTables =
    [
        "ButtonActions", "ButtonAppearances", "ButtonGeometries", "ButtonPlacements",
        "Buttons", "DraftRecoveryMetadata", "EditDrafts", "Pages", "PhotoReferences",
        "Profile", "ProfileSettings", "RecordReferences", "VersionedEdits"
    ];

    [Test]
    public async Task ValidateBackup_WhenProfileAndDatabaseAreValid_Succeeds()
    {
        using var directory = new TemporaryDirectory();
        var archivePath = await CreateArchiveAsync(directory.Path, new Profile { Id = Guid.NewGuid() }, includeRequiredTables: true);

        var service = new LocalBackupService();

        await service.ValidateBackup(archivePath);
    }

    [Test]
    public async Task ValidateBackup_WhenProfileIdIsEmpty_ThrowsInvalidDataException()
    {
        using var directory = new TemporaryDirectory();
        var archivePath = await CreateArchiveAsync(directory.Path, new Profile(), includeRequiredTables: true);
        var service = new LocalBackupService();

        var act = () => service.ValidateBackup(archivePath);

        await act.Should().ThrowAsync<InvalidDataException>();
    }

    [Test]
    public async Task ValidateBackup_WhenDatabaseIsMissingRequiredTables_ThrowsInvalidDataException()
    {
        using var directory = new TemporaryDirectory();
        var archivePath = await CreateArchiveAsync(directory.Path, new Profile { Id = Guid.NewGuid() }, includeRequiredTables: false);
        var service = new LocalBackupService();

        var act = () => service.ValidateBackup(archivePath);

        await act.Should().ThrowAsync<InvalidDataException>();
    }

    private static async Task<string> CreateArchiveAsync(string directoryPath, Profile profile, bool includeRequiredTables)
    {
        var databasePath = Path.Combine(directoryPath, "Disability.db");
        await CreateDatabaseAsync(databasePath, includeRequiredTables);

        var archivePath = Path.Combine(directoryPath, "test.connectionbackup");
        await using var archiveStream = File.Create(archivePath);
        using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create);

        var profileEntry = archive.CreateEntry("profile.json");
        await using (var profileStream = profileEntry.Open())
            await JsonSerializer.SerializeAsync(profileStream, profile);

        var databaseEntry = archive.CreateEntry("Disability.db");
        await using var databaseEntryStream = databaseEntry.Open();
        await using var databaseStream = File.OpenRead(databasePath);
        await databaseStream.CopyToAsync(databaseEntryStream);

        return archivePath;
    }

    private static async Task CreateDatabaseAsync(string databasePath, bool includeRequiredTables)
    {
        await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString());
        await connection.OpenAsync();

        if (!includeRequiredTables)
            return;

        await using var command = connection.CreateCommand();
        command.CommandText = string.Join(Environment.NewLine,
            RequiredTables.Select(table => $"CREATE TABLE \"{table}\" (Id INTEGER);"));
        await command.ExecuteNonQueryAsync();
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), $"ProjectConnectionBackupTests-{Guid.NewGuid():N}");

        public TemporaryDirectory() => Directory.CreateDirectory(Path);

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}