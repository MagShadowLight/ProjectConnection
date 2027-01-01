namespace ProjectConnection.Backup.Interfaces;

public interface IBackupService
{
    public Task<string> CreateBackup(string dstpath, bool isEncrypt, string password, CancellationToken ct);
    public Task RestoreBackup(string path, string password, CancellationToken ct);
    public Task ValidateBackup(string path, bool isEncrypt, string password, CancellationToken ct = default);
    // TODO: Might use it for automatic backup creation and deletion before Release 1.0
    // public void DeleteOldBackup(int days, CancellationToken ct);
}
