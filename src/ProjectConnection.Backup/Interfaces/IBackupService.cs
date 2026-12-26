namespace ProjectConnection.Backup.Interfaces;

public interface IBackupService
{
    public Task<string> CreateBackup(string dstpath, bool isEncrypt, string password, CancellationToken ct);
    public Task RestoreBackup(string path, string password, CancellationToken ct);
    public void ValidateBackup(string path, CancellationToken ct);
    public void DeleteOldBackup(int days, CancellationToken ct);
}
