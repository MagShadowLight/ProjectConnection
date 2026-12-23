using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ProjectConnection.Storage.Context;

namespace ProjectConnection.Tests;

public class DatabaseModelSnapshotTests
{
    [Test]
    public void ModelSnapshotMatchesCurrentModel()
    {
        using var db = new AACDBContext();

        db.Database.HasPendingModelChanges().Should().BeFalse();
    }
}