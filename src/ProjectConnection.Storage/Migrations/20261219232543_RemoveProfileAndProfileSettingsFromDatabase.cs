using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261219232543_RemoveProfileAndProfileSettingsFromDatabase : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Pages_Profiles_ProfileId",
            table: "Pages");

        migrationBuilder.DropForeignKey(
            name: "FK_Profiles_Pages_HomePageId",
            table: "Profiles");

        migrationBuilder.DropForeignKey(
            name: "FK_Profiles_ProfileSettings_SettingsId",
            table: "Profiles");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Profiles",
            table: "Profiles");

        migrationBuilder.DropIndex(
            name: "IX_Profiles_HomePageId",
            table: "Profiles");

        migrationBuilder.DropIndex(
            name: "IX_Profiles_SettingsId",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "SettingsId",
            table: "Profiles");

        migrationBuilder.RenameTable(
            name: "Profiles",
            newName: "Profile");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Profile",
            table: "Profile",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Pages_Profile_ProfileId",
            table: "Pages",
            column: "ProfileId",
            principalTable: "Profile",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Pages_Profile_ProfileId",
            table: "Pages");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Profile",
            table: "Profile");

        migrationBuilder.RenameTable(
            name: "Profile",
            newName: "Profiles");

        migrationBuilder.AddColumn<Guid>(
            name: "SettingsId",
            table: "Profiles",
            type: "TEXT",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddPrimaryKey(
            name: "PK_Profiles",
            table: "Profiles",
            column: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_HomePageId",
            table: "Profiles",
            column: "HomePageId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_SettingsId",
            table: "Profiles",
            column: "SettingsId");

        migrationBuilder.AddForeignKey(
            name: "FK_Pages_Profiles_ProfileId",
            table: "Pages",
            column: "ProfileId",
            principalTable: "Profiles",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Profiles_Pages_HomePageId",
            table: "Profiles",
            column: "HomePageId",
            principalTable: "Pages",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Profiles_ProfileSettings_SettingsId",
            table: "Profiles",
            column: "SettingsId",
            principalTable: "ProfileSettings",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
