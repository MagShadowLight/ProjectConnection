using DefaultNamespace;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Core.Services;

public class ProfileService(IDbContextFactory<AACDBContext> factory, ILogger<ProfileService> logger) : IService<Profile>
{
    public Task<List<Profile>> GetAll(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Profile> GetById(CancellationToken ct, Guid id)
    {
        throw new NotImplementedException();
    }
}
