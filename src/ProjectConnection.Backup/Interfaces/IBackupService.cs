namespace ProjectConnection.Backup.Interfaces;

public interface IBackupService
{
    public Task CreateBackup(string dstpath, CancellationToken ct);
    public void RestoreBackup(string path, CancellationToken ct);
    public void ValidateBackup(string path, CancellationToken ct);
    public void DeleteOldBackup(int days, CancellationToken ct);
}
