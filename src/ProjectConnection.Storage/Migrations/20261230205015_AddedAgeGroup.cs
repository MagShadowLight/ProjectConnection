using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261230205015_AddedAgeGroup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AgeGroup",
            table: "Profile",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AgeGroup",
            table: "Profile");
    }
}
