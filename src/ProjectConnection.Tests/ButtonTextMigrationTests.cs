using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ProjectConnection.Storage.Context;

namespace ProjectConnection.Tests;

public class ButtonTextMigrationTests
{
    private const string ExistingMigration = "20261219034513_AddButtonText";

    [Test]
    public async Task Migrate_CopiesAllActionTextAndAllowsNullButtonText()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AACDBContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AACDBContext(options);
        await db.Database.MigrateAsync(ExistingMigration);

        var insertTextButtonId = Guid.NewGuid();
        var navigateButtonId = Guid.NewGuid();
        await ExecuteSqlAsync(connection, """
            INSERT INTO Buttons (Id, Label, Text, HasPhoto)
            VALUES ($id, $label, '', 0);
            """,
            ("$id", insertTextButtonId.ToString()),
            ("$label", "Text button"));
        await ExecuteSqlAsync(connection, """
            INSERT INTO Buttons (Id, Label, Text, HasPhoto)
            VALUES ($id, $label, '', 0);
            """,
            ("$id", navigateButtonId.ToString()),
            ("$label", "Navigate button"));
        await ExecuteSqlAsync(connection, """
            INSERT INTO ButtonActions (Id, ButtonId, ActionType, "Order", Text)
            VALUES ($id, $buttonId, 'insert_text', 0, 'Copied text');
            """,
            ("$id", Guid.NewGuid().ToString()),
            ("$buttonId", insertTextButtonId.ToString()));
        await ExecuteSqlAsync(connection, """
            INSERT INTO ButtonActions (Id, ButtonId, ActionType, "Order", Text)
            VALUES ($id, $buttonId, 'navigate', 0, NULL);
            """,
            ("$id", Guid.NewGuid().ToString()),
            ("$buttonId", navigateButtonId.ToString()));

        await db.Database.MigrateAsync();

        var copiedText = await db.Buttons.AsNoTracking()
            .Where(button => button.Label == "Text button")
            .Select(button => button.Text)
            .SingleAsync();
        copiedText.Should().Be("Copied text");

        var nullText = await db.Buttons.AsNoTracking()
            .Where(button => button.Label == "Navigate button")
            .Select(button => button.Text)
            .SingleAsync();
        nullText.Should().BeNull();

        (await db.ButtonActions.CountAsync()).Should().Be(2);
    }

    private static async Task ExecuteSqlAsync(
        SqliteConnection connection,
        string commandText,
        params (string Name, object Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        await command.ExecuteNonQueryAsync();
    }
}