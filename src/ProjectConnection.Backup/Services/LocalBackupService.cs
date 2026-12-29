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
            foreach (var file in Directory.EnumerateFiles(photoPath, "*"))
            {
                if (!Directory.Exists(distPhotoPath))
                    Directory.CreateDirectory(distPhotoPath);
                File.Copy(file, Path.Combine(distPhotoPath, Path.GetFileName(file)), true);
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
        try
        {
            var stagingDir = Path.Combine(Path.GetTempPath(), $"Backup-{DateTime.UtcNow:yyyyMMdd-hh_mm_ss}");
            if (!Directory.Exists(stagingDir))
                Directory.CreateDirectory(stagingDir);
            var isEncrypted = IsPasswordProtected(path);
            if (isEncrypted)
                await ZipFile.ExtractToDirectoryAsync(path, stagingDir, new ZipExtractionOptions
                {
                    Password = password.AsMemory()
                }, ct);
            else
                await ZipFile.ExtractToDirectoryAsync(path, stagingDir, ct);
            var archiveDir = stagingDir;
            if (!Directory.Exists(archiveDir))
                throw new Exception("The backup archive is invalid!");
            var profilePath = Path.Combine(archiveDir, "profile.json");
            var databasePath = Path.Combine(archiveDir, "Disability.db");
            var photoPath = Path.Combine(archiveDir, "Photos");
            File.Move(profilePath,
                Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, Path.GetFileName(profilePath)), true);
            await DatabaseHelpers.BackupDatabase(databasePath, ProjectConnectionFilePaths.DatabasePath, ct);
            if (Directory.Exists(ProjectConnectionFilePaths.PhotoDirectory))
                Directory.Delete(ProjectConnectionFilePaths.PhotoDirectory, true);
            Directory.CreateDirectory(ProjectConnectionFilePaths.PhotoDirectory);
            foreach (var file in Directory.EnumerateFiles(photoPath))
            {
                File.Move(file, Path.Combine(ProjectConnectionFilePaths.PhotoDirectory, Path.GetFileName(file)), true);
            }

            Directory.Delete(archiveDir, true);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to restore backup. Reason: {ex.Message}", ex);
        }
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

    public async void DeleteOldBackup(int days, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public static bool IsPasswordProtected(string path)
    {
        using (ZipArchive archive = ZipFile.OpenRead(path))
            return archive.Entries.Any(e => e.IsEncrypted);
    }
}
