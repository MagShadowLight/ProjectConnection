using System.IO.Compression;
using System.Globalization;
using System.Text.Json;
using FluentAssertions.Execution;
using ProjectConnection.Backup.Helpers;
using Microsoft.Data.Sqlite;
using ProjectConnection.Backup.Services;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class LocalBackupServiceTests
{
    private static string? _lastStagingSecond;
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

    [Test]
    public async Task ValidateBackup_WhenArchiveIsMissingRequiredEntries_ThrowsInvalidDataException()
    {
        // Junie-generated test: please review this test before relying on it.
        using var directory = new TemporaryDirectory();
        var archivePath = await CreateIncompleteArchiveAsync(directory.Path);
        var service = new LocalBackupService();

        var act = () => service.ValidateBackup(archivePath);

        await act.Should().ThrowAsync<InvalidDataException>();
    }

    [Test]
    public async Task ValidateBackup_WhenFileIsNotAnArchive_ThrowsInvalidDataException()
    {
        // Junie-generated test: please review this test before relying on it.
        using var directory = new TemporaryDirectory();
        var archivePath = Path.Combine(directory.Path, "malformed.connectionbackup");
        await File.WriteAllTextAsync(archivePath, "not a zip archive");
        var service = new LocalBackupService();

        var act = () => service.ValidateBackup(archivePath);

        await act.Should().ThrowAsync<InvalidDataException>();
    }

    [Test]
    public async Task CreateAndRestoreBackup_WhenArchiveIsUnencrypted_RestoresProfileDatabaseAndPhotos()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var savedProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#123456" };
        await SeedAppDataAsync(savedProfile, buttonId: 101, photoContents: "saved photo");
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var archivePath = await service.CreateBackup(directory.Path);
            await service.ValidateBackup(archivePath);

            await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 202, photoContents: "replacement photo");
            stagePaths.UnionWith(GetAvailableStagingPaths());
            await service.RestoreBackup(archivePath, string.Empty, CancellationToken.None);

            (await ReadProfileAsync()).Id.Should().Be(savedProfile.Id);
            (await ReadButtonIdAsync()).Should().Be(101);
            (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                .Should().Be("saved photo");
            stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task CreateAndRestoreBackup_WhenArchiveIsEncrypted_RestoresProfileDatabaseAndPhotos()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        const string password = "test-password-42";
        var savedProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#654321" };
        await SeedAppDataAsync(savedProfile, buttonId: 303, photoContents: "encrypted photo");
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var archivePath = await service.CreateBackup(directory.Path, isEncrypt: true, password: password);
            await service.ValidateBackup(archivePath, isEncrypt: true, password);

            await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 404, photoContents: "replacement photo");
            stagePaths.UnionWith(GetAvailableStagingPaths());
            await service.RestoreBackup(archivePath, password, CancellationToken.None);

            (await ReadProfileAsync()).Id.Should().Be(savedProfile.Id);
            (await ReadButtonIdAsync()).Should().Be(303);
            (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                .Should().Be("encrypted photo");
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task RestoreBackup_WhenArchiveHasNoPhotos_RestoresProfileAndDatabase()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var restoredProfile = new Profile { Id = Guid.NewGuid() };
        await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 505, photoContents: "existing photo");
        var archivePath = await CreateRestoreArchiveAsync(
            directory.Path, restoredProfile, buttonId: 606, includePhotos: false);
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            await service.RestoreBackup(archivePath, string.Empty, CancellationToken.None);

            (await ReadProfileAsync()).Id.Should().Be(restoredProfile.Id);
            (await ReadButtonIdAsync()).Should().Be(606);
            (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                .Should().Be("existing photo");
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task RestoreBackup_WhenCanceledDuringValidation_PropagatesCancellationAndLeavesNoStagingDirectory()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var originalProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#abcdef" };
        await SeedAppDataAsync(originalProfile, buttonId: 707, photoContents: "preserved photo");
        var archivePath = await CreateRestoreArchiveAsync(
            directory.Path, new Profile { Id = Guid.NewGuid() }, buttonId: 808, includePhotos: true);
        var service = new LocalBackupService();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var act = () => service.RestoreBackup(archivePath, string.Empty, cancellation.Token);

            await act.Should().ThrowAsync<OperationCanceledException>();

            using (new AssertionScope())
            {
                (await ReadProfileAsync()).Id.Should().Be(originalProfile.Id);
                (await ReadButtonIdAsync()).Should().Be(707);
                (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                    .Should().Be("preserved photo");
                stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
            }
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task RestoreBackup_WhenCanceledDuringStaging_PreservesLiveDataAndRemovesStagingDirectory()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var originalProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#abcdef" };
        await SeedAppDataAsync(originalProfile, buttonId: 717, photoContents: "preserved photo");
        var archivePath = await CreateRestoreArchiveAsync(
            directory.Path, new Profile { Id = Guid.NewGuid() }, buttonId: 818, includePhotos: true);
        using var cancellation = new CancellationTokenSource();
        var service = new LocalBackupService(
            async (source, destination, ct) =>
            {
                cancellation.Cancel();
                await DatabaseHelpers.BackupDatabase(source, destination, ct);
            },
            Directory.Move);

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var act = () => service.RestoreBackup(archivePath, string.Empty, cancellation.Token);

            await act.Should().ThrowAsync<OperationCanceledException>();

            using (new AssertionScope())
            {
                var restoredProfile = await ReadProfileAsync();
                restoredProfile.Id.Should().Be(originalProfile.Id);
                restoredProfile.AccentColor.Should().Be(originalProfile.AccentColor);
                (await ReadButtonIdAsync()).Should().Be(717);
                (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                    .Should().Be("preserved photo");
                stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
            }
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task RestoreBackup_WhenPhotoCommitFails_RollsBackProfileDatabaseAndPhotos()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var originalProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#abcdef" };
        await SeedAppDataAsync(originalProfile, buttonId: 727, photoContents: "preserved photo");
        var archivePath = await CreateRestoreArchiveAsync(
            directory.Path, new Profile { Id = Guid.NewGuid() }, buttonId: 828, includePhotos: true);
        var service = new LocalBackupService(
            DatabaseHelpers.BackupDatabase,
            (source, destination) =>
            {
                if (Path.GetFileName(source) == "RestorePhotos")
                    throw new IOException("Injected photo commit failure.");

                Directory.Move(source, destination);
            });

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var act = () => service.RestoreBackup(archivePath, string.Empty, CancellationToken.None);

            var exception = await act.Should().ThrowAsync<Exception>()
                .WithMessage("Failed to restore backup.*");

            using (new AssertionScope())
            {
                exception.Which.InnerException.Should().BeOfType<IOException>()
                    .Which.Message.Should().Be("Injected photo commit failure.");
                var restoredProfile = await ReadProfileAsync();
                restoredProfile.Id.Should().Be(originalProfile.Id);
                restoredProfile.AccentColor.Should().Be(originalProfile.AccentColor);
                (await ReadButtonIdAsync()).Should().Be(727);
                (await File.ReadAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")))
                    .Should().Be("preserved photo");
                stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
            }
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task RestoreBackup_WhenPhotosEntryIsNotDirectory_PreservesExistingDataAndRemovesStagingDirectory()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        var originalProfile = new Profile { Id = Guid.NewGuid(), AccentColor = "#abcdef" };
        await SeedAppDataAsync(originalProfile, buttonId: 707, photoContents: "preserved photo");
        var archivePath = await CreateRestoreArchiveAsync(
            directory.Path, new Profile { Id = Guid.NewGuid() }, buttonId: 808,
            includePhotos: false, photosEntryIsFile: true);
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var act = () => service.RestoreBackup(archivePath, string.Empty, CancellationToken.None);
            await act.Should().ThrowAsync<Exception>().WithMessage("Failed to restore backup.*");

            using (new AssertionScope())
            {
                (await ReadProfileAsync()).Id.Should().Be(originalProfile.Id);
                (await ReadButtonIdAsync()).Should().Be(707);
                File.Exists(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt")).Should().BeTrue();
                stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
            }
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task CreateBackup_WhenPhotosDirectoryIsMissing_CreatesValidArchiveWithoutPhotosEntry()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 909, photoContents: "photo");
        Directory.Delete(ProjectConnectionFilePaths.PhotoDirectory, recursive: true);
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var archivePath = await service.CreateBackup(directory.Path);

            await service.ValidateBackup(archivePath);
            using var archive = ZipFile.OpenRead(archivePath);
            var entryNames = archive.Entries.Select(entry => entry.FullName).ToArray();
            entryNames.Should().Contain("profile.json");
            entryNames.Should().Contain("Disability.db");
            entryNames.Should().NotContain(name => name.StartsWith("Photos/", StringComparison.Ordinal));
            stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task CreateBackup_WhenPhotosHaveNestedDirectories_IncludesOnlyTopLevelFiles()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 910, photoContents: "top-level photo");
        var nestedPhotoDirectory = Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "Nested");
        Directory.CreateDirectory(nestedPhotoDirectory);
        await File.WriteAllTextAsync(Path.Combine(nestedPhotoDirectory, "nested.txt"), "nested photo");
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var archivePath = await service.CreateBackup(directory.Path);

            using var archive = ZipFile.OpenRead(archivePath);
            var entryNames = archive.Entries.Select(entry => entry.FullName).ToArray();
            entryNames.Should().Contain("Photos/photo.txt");
            entryNames.Should().NotContain("Photos/Nested/nested.txt");
            stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
    }

    [Test]
    public async Task CreateBackup_WhenSuccessful_RemovesStagingDirectory()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryAppDataContext();
        using var directory = new TemporaryDirectory();
        var stagePaths = new HashSet<string>();
        await SeedAppDataAsync(new Profile { Id = Guid.NewGuid() }, buttonId: 909, photoContents: "photo");
        var service = new LocalBackupService();

        try
        {
            await WaitForFreshStagingSecondAsync();
            stagePaths.UnionWith(GetAvailableStagingPaths());
            var archivePath = await service.CreateBackup(directory.Path);

            File.Exists(archivePath).Should().BeTrue();
            stagePaths.Should().OnlyContain(path => !Directory.Exists(path));
        }
        finally
        {
            DeleteStagingDirectories(stagePaths);
        }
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

    private static async Task<string> CreateIncompleteArchiveAsync(string directoryPath)
    {
        var archivePath = Path.Combine(directoryPath, "incomplete.connectionbackup");
        await using var archiveStream = File.Create(archivePath);
        using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create);
        var profileEntry = archive.CreateEntry("profile.json");
        await using var profileStream = profileEntry.Open();
        await JsonSerializer.SerializeAsync(profileStream, new Profile { Id = Guid.NewGuid() });
        return archivePath;
    }

    private static async Task<string> CreateRestoreArchiveAsync(
        string directoryPath,
        Profile profile,
        long buttonId,
        bool includePhotos,
        bool photosEntryIsFile = false)
    {
        var databasePath = Path.Combine(directoryPath, $"{Guid.NewGuid():N}.db");
        await CreateDatabaseAsync(databasePath, includeRequiredTables: true, buttonId: buttonId);

        var archivePath = Path.Combine(directoryPath, $"restore-{Guid.NewGuid():N}.connectionbackup");
        await using var archiveStream = File.Create(archivePath);
        using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create);

        var profileEntry = archive.CreateEntry("profile.json");
        await using (var profileStream = profileEntry.Open())
            await JsonSerializer.SerializeAsync(profileStream, profile);

        var databaseEntry = archive.CreateEntry("Disability.db");
        await using (var databaseEntryStream = databaseEntry.Open())
        await using (var databaseStream = File.OpenRead(databasePath))
            await databaseStream.CopyToAsync(databaseEntryStream);

        if (photosEntryIsFile)
        {
            var photoEntry = archive.CreateEntry("Photos");
            await using var photoStream = photoEntry.Open();
            await using var writer = new StreamWriter(photoStream);
            await writer.WriteAsync("not a directory");
        }
        else if (includePhotos)
        {
            var photoEntry = archive.CreateEntry("Photos/photo.txt");
            await using var photoStream = photoEntry.Open();
            await using var writer = new StreamWriter(photoStream);
            await writer.WriteAsync("archive photo");
        }

        return archivePath;
    }

    private static async Task CreateDatabaseAsync(string databasePath, bool includeRequiredTables, long? buttonId = null)
    {
        await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Pooling = false
        }.ToString());
        await connection.OpenAsync();

        if (!includeRequiredTables)
            return;

        await using var command = connection.CreateCommand();
        command.CommandText = string.Join(Environment.NewLine,
            RequiredTables.Select(table => $"CREATE TABLE \"{table}\" (Id INTEGER);"));
        if (buttonId is not null)
            command.CommandText += $" INSERT INTO Buttons (Id) VALUES ({buttonId.Value});";
        await command.ExecuteNonQueryAsync();
    }

    private static async Task SeedAppDataAsync(Profile profile, long buttonId, string photoContents)
    {
        Directory.CreateDirectory(ProjectConnectionFilePaths.ConfigsDirectory);
        Directory.CreateDirectory(Path.GetDirectoryName(ProjectConnectionFilePaths.DatabasePath)!);
        Directory.CreateDirectory(ProjectConnectionFilePaths.PhotoDirectory);
        await using (var profileStream = File.Create(Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, "profile.json")))
            await JsonSerializer.SerializeAsync(profileStream, profile);
        if (File.Exists(ProjectConnectionFilePaths.DatabasePath))
            File.Delete(ProjectConnectionFilePaths.DatabasePath);
        await CreateDatabaseAsync(ProjectConnectionFilePaths.DatabasePath, includeRequiredTables: true, buttonId: buttonId);
        await File.WriteAllTextAsync(Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, "photo.txt"), photoContents);
    }

    private static async Task<Profile> ReadProfileAsync()
    {
        await using var profileStream = File.OpenRead(Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, "profile.json"));
        return (await JsonSerializer.DeserializeAsync<Profile>(profileStream))!;
    }

    private static async Task<long> ReadButtonIdAsync()
    {
        await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = ProjectConnectionFilePaths.DatabasePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        }.ToString());
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id FROM Buttons LIMIT 1;";
        return (long)(await command.ExecuteScalarAsync())!;
    }

    private static string[] GetAvailableStagingPaths()
    {
        var now = DateTime.UtcNow;
        var paths = Enumerable.Range(0, 3)
            .Select(seconds => Path.Combine(Path.GetTempPath(), $"Backup-{now.AddSeconds(seconds):yyyyMMdd-hh_mm_ss}"))
            .ToArray();
        if (paths.Any(Directory.Exists))
            Assert.Ignore("A LocalBackupService staging directory already exists for the test time window.");
        return paths;
    }

    private static async Task WaitForFreshStagingSecondAsync()
    {
        var current = DateTime.UtcNow;
        var currentSecond = current.ToString("yyyyMMdd-hh_mm_ss", CultureInfo.CurrentCulture);
        while (string.Equals(currentSecond, _lastStagingSecond, StringComparison.Ordinal))
        {
            var nextSecond = new DateTime(
                current.Ticks - current.Ticks % TimeSpan.TicksPerSecond,
                DateTimeKind.Utc).AddSeconds(1);
            await Task.Delay(nextSecond - current);
            current = DateTime.UtcNow;
            currentSecond = current.ToString("yyyyMMdd-hh_mm_ss", CultureInfo.CurrentCulture);
        }

        _lastStagingSecond = currentSecond;
    }

    private static void DeleteStagingDirectories(IEnumerable<string> paths)
    {
        foreach (var path in paths)
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
    }

    private sealed class TemporaryAppDataContext : IDisposable
    {
        private readonly string _path = Path.Combine(
            Path.GetTempPath(), $"ProjectConnectionAppDataTests-{Guid.NewGuid():N}");
        private readonly string? _originalXdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        private readonly string? _originalLocalAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");

        public TemporaryAppDataContext()
        {
            Directory.CreateDirectory(_path);
            Environment.SetEnvironmentVariable(
                OperatingSystem.IsWindows() ? "LOCALAPPDATA" : "XDG_DATA_HOME", _path);

            var expectedRoot = Path.GetFullPath(_path) + Path.DirectorySeparatorChar;
            var actualRoot = Path.GetFullPath(ProjectConnectionFilePaths.RootDirectory);
            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;
            if (actualRoot.StartsWith(expectedRoot, comparison))
                return;

            RestoreEnvironment();
            Directory.Delete(_path, recursive: true);
            Assert.Ignore("The platform did not redirect LocalApplicationData to the temporary test directory.");
        }

        public void Dispose()
        {
            RestoreEnvironment();
            if (Directory.Exists(_path))
                Directory.Delete(_path, recursive: true);
        }

        private void RestoreEnvironment()
        {
            Environment.SetEnvironmentVariable("XDG_DATA_HOME", _originalXdgDataHome);
            Environment.SetEnvironmentVariable("LOCALAPPDATA", _originalLocalAppData);
        }
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), $"ProjectConnectionBackupTests-{Guid.NewGuid():N}");

        public TemporaryDirectory() => Directory.CreateDirectory(Path);

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}