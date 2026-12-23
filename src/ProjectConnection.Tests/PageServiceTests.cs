using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using ProjectConnection.Core.Services;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Tests;

public class PageServiceTests
{
    [Test]
    public async Task GetById_WhenPageExists_ReturnsTheMatchingPage()
    {
        var pageId = Guid.NewGuid();
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AACDBContext>()
            .UseSqlite(connection)
            .Options;

        await using (var db = new AACDBContext(options))
        {
            await db.Database.EnsureCreatedAsync();
            var pageIdText = pageId.ToString("D");
            await db.Database.ExecuteSqlAsync(
                $"INSERT INTO Pages (Id, Name, ProfileId) VALUES ({pageIdText}, {"People"}, {null})");
        }

        var service = new PageService(new DbContextFactory(options), NullLogger<PageService>.Instance);

        var page = await service.GetById(CancellationToken.None, pageId);

        page.Id.Should().Be(pageId);
        page.Name.Should().Be("People");
    }


    [Test]
    public async Task GetById_WhenDatabaseAccessFails_PropagatesTheException()
    {
        var exception = new InvalidOperationException("Database unavailable.");
        var service = new PageService(new ThrowingDbContextFactory(exception), NullLogger<PageService>.Instance);

        var act = () => service.GetById(CancellationToken.None, Guid.NewGuid());

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage(exception.Message);
    }

    private sealed class DbContextFactory(DbContextOptions<AACDBContext> options) : IDbContextFactory<AACDBContext>
    {
        public AACDBContext CreateDbContext() => new(options);

        public Task<AACDBContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new AACDBContext(options));
    }


    private sealed class ThrowingDbContextFactory(Exception exception) : IDbContextFactory<AACDBContext>
    {
        public AACDBContext CreateDbContext() => throw exception;

        public Task<AACDBContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromException<AACDBContext>(exception);
    }
}