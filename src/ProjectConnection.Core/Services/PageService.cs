using System.Diagnostics;
using Dapper;
using DefaultNamespace;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Core.Services;

public class PageService(IDbContextFactory<AACDBContext> factory, ILogger<PageService> logger) : IService<Page>
{
    public async Task<List<Page>> GetAll(CancellationToken ct)
    {
        try
        {
            Stopwatch sw = Stopwatch.StartNew();
            await using var db = await factory.CreateDbContextAsync(ct);
            var sql = File.ReadAllText(ProjectConnectionFilePaths.GetQueryPath("GetAllPages.sql"));
            var pages = await db.Database.GetDbConnection().QueryAsync<Page>(sql);
            return pages.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return new List<Page>();
        }
    }

    public async Task<Page> GetById(CancellationToken ct, Guid id)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            const string sql = "SELECT Id, Name, ProfileId FROM Pages WHERE Id = @id";
            var row = await db.Database.GetDbConnection()
                .QuerySingleOrDefaultAsync<PageRow>(
                    new CommandDefinition(sql, new { id = id.ToString("D") }, cancellationToken: ct))
                ?? throw new KeyNotFoundException($"Page '{id}' was not found.");
            var page = new Page
            {
                Id = Guid.Parse(row.Id),
                Name = row.Name,
                ProfileId = row.ProfileId is null ? null : Guid.Parse(row.ProfileId)
            };
            logger.LogInformation("Loaded page {PageId} in {ElapsedMilliseconds} ms", id, sw.ElapsedMilliseconds);
            return page;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load page {PageId} from {DatabasePath}", id, ProjectConnectionFilePaths.DatabasePath);
            throw;
        }
    }

    private sealed class PageRow
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ProfileId { get; set; }
    }

    public async Task<Page> GetByName(CancellationToken ct, string name)
    {
        try {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            await using var db = await factory.CreateDbContextAsync(ct);
            var page = await db.Pages
                .Where(p => p.Name.Equals(name))
                .FirstOrDefaultAsync(ct);
            sw.Stop();
            logger.LogInformation($"Time taken: {sw.ElapsedMilliseconds} ms");
            return page!;
        } catch (Exception ex) {
            logger.LogError(ex.Message);
            return new Page();
        }
    }
}
