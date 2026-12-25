using System.IO.Compression;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Data.Sqlite;
using ProjectConnection.Backup.Helpers;
using ProjectConnection.Backup.Interfaces;
using ProjectConnection.Storage.Context;
using ZipFile = System.IO.Compression.ZipFile;

namespace ProjectConnection.Backup.Services;

public class LocalBackupService : IBackupService
{
    public async Task CreateBackup(string dstpath, CancellationToken ct)
    {
        await DatabaseHelpers.BackupDatabase(dstpath, ct);
        var profilePath = Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, "profile.json");
        File.Copy(profilePath, Path.Combine(dstpath, "profile.json"), true);
        await ZipFile.CreateFromDirectoryAsync(sourceDirectoryName: dstpath, destinationArchiveFileName: $"Backup-{DateTime.UtcNow:yyyyMMdd-hh_mm_ss}.connectionbackup", compressionLevel: CompressionLevel.Optimal, includeBaseDirectory: true, cancellationToken: ct);
        File.Delete(profilePath);
        File.Delete(Path.Combine(dstpath, "Disability.db"));
    }

    public async void RestoreBackup(string path, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async void ValidateBackup(string path, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async void DeleteOldBackup(int days, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task ProtectBackup(string path, string password, CancellationToken ct)
    {
        var tempPath = path + ".tmp";
        try
        {
            using (var source = new ICSharpCode.SharpZipLib.Zip.ZipFile(path))
            using (var output = new ZipOutputStream(File.Create(tempPath))
                   {
                       Password = password
                   })
            {
                output.SetLevel(9);
                foreach (ZipEntry entry in source)
                {
                    var copiedEntry = new ZipEntry(entry.Name);
                    if (!entry.IsDirectory)
                        copiedEntry.AESKeySize = 256;

                    await output.PutNextEntryAsync(copiedEntry, ct);
                    if (!entry.IsDirectory)
                    {
                        using var input = source.GetInputStream(entry);
                        await input.CopyToAsync(output, ct);
                    }

                    await output.CloseEntryAsync(ct);
                }

                await output.FinishAsync(ct);
            }
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }
}
