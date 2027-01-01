using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Data.Sqlite;
using ProjectConnection.Backup.Helpers;
using ProjectConnection.Backup.Interfaces;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;
using ZipEncryptionMethod = System.IO.Compression.ZipEncryptionMethod;
using ZipFile = System.IO.Compression.ZipFile;

namespace ProjectConnection.Backup.Services;

public class LocalBackupService : IBackupService
{
    private readonly Func<string, string, CancellationToken, Task> _backupDatabase;
    private readonly Action<string, string> _moveDirectory;

    public LocalBackupService() : this(DatabaseHelpers.BackupDatabase, Directory.Move)
    {
    }

    internal LocalBackupService(
        Func<string, string, CancellationToken, Task> backupDatabase,
        Action<string, string> moveDirectory)
    {
        _backupDatabase = backupDatabase;
        _moveDirectory = moveDirectory;
    }

    private static readonly JsonSerializerOptions ProfileJsonOptions = new()
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    };
    
    public async Task<string> CreateBackup(string dstpath, bool isEncrypt = false, string password = "", CancellationToken ct = default)
    {
        var stagingDir = Path.Combine(Path.GetTempPath(), $"Backup-{DateTime.UtcNow:yyyyMMdd-hh_mm_ss}");
        var profilePath = Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, "profile.json");
        var distProfilePath = Path.Combine(stagingDir, "profile.json");
        var photoPath = Path.Combine(ProjectConnectionFilePaths.PhotoDirectory);
        var distPhotoPath = Path.Combine(stagingDir, "Photos");
        Directory.CreateDirectory(stagingDir);
        try
        {
            await DatabaseHelpers.BackupDatabase(ProjectConnectionFilePaths.DatabasePath, Path.Combine(stagingDir, "Disability.db"), ct);
            File.Copy(profilePath, distProfilePath, true);
            if (Directory.Exists(photoPath))
            {
                foreach (var file in Directory.EnumerateFiles(photoPath, "*"))
                {
                    if (!Directory.Exists(distPhotoPath))
                        Directory.CreateDirectory(distPhotoPath);
                    File.Copy(file, Path.Combine(distPhotoPath, Path.GetFileName(file)), true);
                }
            }

            var archivePath = Path.Combine(dstpath, $"Backup-{DateTime.UtcNow:yyyyMMdd-hh_mm_ss}.connectionbackup");
            if (isEncrypt)
                await ZipFile.CreateFromDirectoryAsync(sourceDirectoryName: stagingDir,
                    destinationArchiveFileName: archivePath,
                    options: new ZipFileCreationOptions()
                    {
                        Password = password.AsMemory(),
                        EncryptionMethod = ZipEncryptionMethod.Aes256,
                        CompressionLevel = CompressionLevel.Optimal
                    },
                    cancellationToken: ct);
            else
                await ZipFile.CreateFromDirectoryAsync(sourceDirectoryName: stagingDir,
                    destinationArchiveFileName: archivePath,
                    compressionLevel: CompressionLevel.Optimal, includeBaseDirectory: false, cancellationToken: ct);
            return archivePath;
        }
        catch (Exception ex)
        {
            if (Directory.Exists(stagingDir))
                Directory.Delete(stagingDir, recursive: true);
            throw new Exception(ex.Message);
        }
        finally
        {
            if (Directory.Exists(stagingDir))
                Directory.Delete(stagingDir, recursive: true);
        }
    }

    public async Task RestoreBackup(string path, string password, CancellationToken ct)
    {
        var stagingDir = Path.Combine(Path.GetTempPath(), $"Backup-{DateTime.UtcNow:yyyyMMdd-hh_mm_ss}");
        Exception? restoreFailure = null;

        try
        {
            var isEncrypted = IsPasswordProtected(path);
            await ValidateBackup(path, isEncrypted, password, ct);

            var archiveDir = Path.Combine(stagingDir, "archive");
            Directory.CreateDirectory(archiveDir);
            if (isEncrypted)
                await ZipFile.ExtractToDirectoryAsync(path, archiveDir, new ZipExtractionOptions
                {
                    Password = password.AsMemory()
                }, ct);
            else
                await ZipFile.ExtractToDirectoryAsync(path, archiveDir, ct);

            var profilePath = Path.Combine(archiveDir, "profile.json");
            var databasePath = Path.Combine(archiveDir, "Disability.db");
            var photoPath = Path.Combine(archiveDir, "Photos");

            if (!File.Exists(profilePath) || !File.Exists(databasePath))
                throw new InvalidDataException("The backup archive is invalid.");
            if (File.Exists(photoPath))
                throw new InvalidDataException("The backup archive is invalid.");

            var profileDestination = Path.Combine(
                ProjectConnectionFilePaths.ConfigsDirectory, Path.GetFileName(profilePath));
            var databaseDestination = ProjectConnectionFilePaths.DatabasePath;
            var photosDestination = ProjectConnectionFilePaths.PhotoDirectory;
            var archiveHasPhotos = Directory.Exists(photoPath);
            if (archiveHasPhotos && File.Exists(photosDestination))
                throw new InvalidDataException("The existing photos path is not a directory.");

            var rollbackDir = Path.Combine(stagingDir, "rollback");
            Directory.CreateDirectory(rollbackDir);
            var rollbackProfilePath = Path.Combine(rollbackDir, "profile.json");
            var rollbackDatabasePath = Path.Combine(rollbackDir, "Disability.db");
            var rollbackPhotosPath = Path.Combine(rollbackDir, "Photos");
            var restorePhotosPath = Path.Combine(rollbackDir, "RestorePhotos");

            var hadProfile = File.Exists(profileDestination);
            if (hadProfile)
                File.Copy(profileDestination, rollbackProfilePath);

            var hadDatabase = File.Exists(databaseDestination);
            if (hadDatabase)
                await _backupDatabase(databaseDestination, rollbackDatabasePath, ct);

            var hadPhotos = Directory.Exists(photosDestination);
            if (archiveHasPhotos)
            {
                if (hadPhotos)
                    CopyDirectory(photosDestination, rollbackPhotosPath);
                CopyTopLevelFiles(photoPath, restorePhotosPath);
            }

            try
            {
                File.Copy(profilePath, profileDestination, true);
                await _backupDatabase(databasePath, databaseDestination, ct);

                if (archiveHasPhotos)
                {
                    if (Directory.Exists(photosDestination))
                        Directory.Delete(photosDestination, true);
                    _moveDirectory(restorePhotosPath, photosDestination);
                }
            }
            catch (Exception commitException)
            {
                try
                {
                    if (hadProfile)
                        File.Copy(rollbackProfilePath, profileDestination, true);
                    else if (File.Exists(profileDestination))
                        File.Delete(profileDestination);

                    if (hadDatabase)
                        await _backupDatabase(rollbackDatabasePath, databaseDestination, CancellationToken.None);
                    else if (File.Exists(databaseDestination))
                        File.Delete(databaseDestination);

                    if (archiveHasPhotos)
                    {
                        if (Directory.Exists(photosDestination))
                            Directory.Delete(photosDestination, true);
                        if (hadPhotos)
                            _moveDirectory(rollbackPhotosPath, photosDestination);
                    }
                }
                catch (Exception rollbackException)
                {
                    throw new AggregateException(
                        "Restore failed and existing data could not be fully restored.",
                        commitException, rollbackException);
                }

                throw;
            }
        }
        catch (OperationCanceledException ex)
        {
            restoreFailure = ex;
            throw;
        }
        catch (Exception ex)
        {
            restoreFailure = ex;
            throw new Exception($"Failed to restore backup. Reason: {ex.Message}", ex);
        }
        finally
        {
            try
            {
                if (Directory.Exists(stagingDir))
                    Directory.Delete(stagingDir, true);
            }
            catch when (restoreFailure is not null)
            {
                
            }
        }
    }

    private static void CopyTopLevelFiles(string sourceDirectory, string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        foreach (var file in Directory.EnumerateFiles(sourceDirectory))
            File.Copy(file, Path.Combine(destinationDirectory, Path.GetFileName(file)), true);
    }

    private static void CopyDirectory(string sourceDirectory, string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        foreach (var file in Directory.EnumerateFiles(sourceDirectory))
            File.Copy(file, Path.Combine(destinationDirectory, Path.GetFileName(file)), true);
        foreach (var directory in Directory.EnumerateDirectories(sourceDirectory))
            CopyDirectory(directory, Path.Combine(destinationDirectory, Path.GetFileName(directory)));
    }

    public async Task ValidateBackup(string path, bool isEncrypt = false, string password = "", CancellationToken ct = default)
    {
        try
        {
            using var archive = ZipFile.OpenRead(path);
            ValidateEntryNames(archive);
            
            var entry = archive.Entries.Single(entry => entry.FullName == "profile.json");
            await using var stream = await (isEncrypt
                ? entry.OpenAsync(password, ct)
                : entry.OpenAsync(ct));

            var profile = await ReadProfileAsync(stream, ct);
            CheckProfile(profile);
            await DatabaseHelpers.ValidateAsync(archive, isEncrypt, password, ct);
        }
        catch (JsonException json)
        {
            throw new JsonException($"Backup validation failed: {json.Message}", json);
        } catch (InvalidDataException ex) 
        {
            throw new InvalidDataException($"Backup validation failed: {ex.Message}", ex);
        } 
    }

    private async Task<Profile?> ReadProfileAsync(Stream stream, CancellationToken ct)
    {
        try
        {
            return await JsonSerializer.DeserializeAsync<Profile>(stream, ProfileJsonOptions, cancellationToken: ct);
        }
        catch (JsonException json)
        {
            throw new InvalidDataException("Backup contains an invalid profile", json);
        }
    }

    private static void ValidateEntryNames(ZipArchive archive)
    {
        var names = archive.Entries
            .Select(entry => entry.FullName.Replace('\\', '/'))
            .ToArray();
        if (names.Count(name => name == "profile.json") != 1 ||
            names.Count(name => name.StartsWith("Disability.db")) != 1)
            throw new InvalidDataException("Invalid backup");
        if (names.Any(name => name.StartsWith('/') ||
                              name.Split('/').Any(part => part == "..")))
            throw new InvalidDataException("Backup contains an unsafe entry path.");
    }

    private static void CheckProfile(Profile? profile)
    {
        if (profile is null || profile.Id.Equals(Guid.Empty))
            throw new InvalidDataException($"Backup validation failed: contain invalid profile.");
    }

    // TODO: Might use it for automatic backup creation and deletion before Release 1.0
    // public async void DeleteOldBackup(int days, CancellationToken ct)
    // {
    //     throw new NotImplementedException();
    // }

    public static bool IsPasswordProtected(string path)
    {
        using (ZipArchive archive = ZipFile.OpenRead(path))
            return archive.Entries.Any(e => e.IsEncrypted);
    }
}
