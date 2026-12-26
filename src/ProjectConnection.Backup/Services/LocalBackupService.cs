using System.Diagnostics;
using System.IO.Compression;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Data.Sqlite;
using ProjectConnection.Backup.Helpers;
using ProjectConnection.Backup.Interfaces;
using ProjectConnection.Storage.Context;
using ZipEncryptionMethod = System.IO.Compression.ZipEncryptionMethod;
using ZipFile = System.IO.Compression.ZipFile;

namespace ProjectConnection.Backup.Services;

public class LocalBackupService : IBackupService
{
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
            await DatabaseHelpers.BackupDatabase(stagingDir, ct);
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
                    compressionLevel: CompressionLevel.Optimal, includeBaseDirectory: true, cancellationToken: ct);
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
            File.Move(databasePath, ProjectConnectionFilePaths.DatabasePath, true);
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

    public async void ValidateBackup(string path, CancellationToken ct)
    {
        throw new NotImplementedException();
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
