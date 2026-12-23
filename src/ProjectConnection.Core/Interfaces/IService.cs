namespace DefaultNamespace;

public interface IService<T>
{
    public Task<List<T>> GetAll(CancellationToken ct);
    public Task<T> GetById(CancellationToken ct, Guid id);
}
