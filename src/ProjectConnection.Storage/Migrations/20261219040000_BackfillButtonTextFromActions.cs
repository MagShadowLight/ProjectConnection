using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ProjectConnection.Storage.Context;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

[DbContext(typeof(AACDBContext))]
[Migration("20261219040000_BackfillButtonTextFromActions")]
public partial class _20261219040000_BackfillButtonTextFromActions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE Buttons
            SET Text = (
                SELECT action.Text
                FROM ButtonActions AS action
                WHERE action.ButtonId = Buttons.Id
                ORDER BY action."Order", action.Id
                LIMIT 1
            )
            WHERE EXISTS (
                SELECT 1
                FROM ButtonActions AS action
                WHERE action.ButtonId = Buttons.Id
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE Buttons
            SET Text = COALESCE((
                SELECT action.Text
                FROM ButtonActions AS action
                WHERE action.ButtonId = Buttons.Id
                    AND action.ActionType = 'insert_text'
                ORDER BY action."Order", action.Id
                LIMIT 1
            ), '');
            """);
    }
}