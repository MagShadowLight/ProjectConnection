using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261219035943_CopyActionTextToButtons : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "Buttons",
            type: "TEXT",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "TEXT");

    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE Buttons SET Text = '' WHERE Text IS NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "Buttons",
            type: "TEXT",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldNullable: true);
    }
}
