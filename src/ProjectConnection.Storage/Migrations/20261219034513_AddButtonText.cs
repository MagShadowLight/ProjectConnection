using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261219034513_AddButtonText : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Text",
            table: "Buttons",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql("""
            UPDATE Buttons
            SET Text = (
                SELECT legacyAction.Text
                FROM ButtonActions AS legacyAction
                WHERE legacyAction.ButtonId = Buttons.Id
                    AND legacyAction.ActionType = 'insert_text'
                ORDER BY legacyAction."Order", legacyAction.Id
                LIMIT 1
            )
            WHERE EXISTS (
                SELECT 1
                FROM ButtonActions AS legacyAction
                WHERE legacyAction.ButtonId = Buttons.Id
                    AND legacyAction.ActionType = 'insert_text'
            );
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Text",
            table: "Buttons");
    }
}
