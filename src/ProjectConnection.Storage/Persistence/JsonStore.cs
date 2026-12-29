using System.Text.Json;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Storage.Persistence;

public sealed class JsonStore<T>
{
    private static readonly SemaphoreSlim _gate = new(1, 1);
    private static readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    private readonly string _dir = Path.Combine(
        ProjectConnectionFilePaths.RootDirectory, "Configs");
    private readonly string _fileName;

    public JsonStore(string fileName)
    {
        _fileName = Path.Combine(_dir, fileName);
    }

    public async Task<T?> LoadAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_fileName))
            return default;

        using var stream = File.OpenRead(_fileName);
        return await JsonSerializer.DeserializeAsync<T>(stream, _options, ct);
    }
    
    public async Task SaveAsync(T value, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            if (!Directory.Exists(_dir))
                Directory.CreateDirectory(_dir);

            var tempfile = _fileName + ".tmp";
            await using (var stream = File.Create(tempfile))
            {
                await JsonSerializer.SerializeAsync(stream, value, _options, ct);
            }

            File.Move(tempfile, _fileName, true);
        }
        finally
        {
            _gate.Release();
        }
    }
}
