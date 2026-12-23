using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261218021947_AddButtonActionPayloads : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "AddSpace",
            table: "ButtonActions",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Order",
            table: "ButtonActions",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "TargetPageId",
            table: "ButtonActions",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Text",
            table: "ButtonActions",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ButtonActions_TargetPageId",
            table: "ButtonActions",
            column: "TargetPageId");

        migrationBuilder.AddForeignKey(
            name: "FK_ButtonActions_Pages_TargetPageId",
            table: "ButtonActions",
            column: "TargetPageId",
            principalTable: "Pages",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ButtonActions_Pages_TargetPageId",
            table: "ButtonActions");

        migrationBuilder.DropIndex(
            name: "IX_ButtonActions_TargetPageId",
            table: "ButtonActions");

        migrationBuilder.DropColumn(
            name: "AddSpace",
            table: "ButtonActions");

        migrationBuilder.DropColumn(
            name: "Order",
            table: "ButtonActions");

        migrationBuilder.DropColumn(
            name: "TargetPageId",
            table: "ButtonActions");

        migrationBuilder.DropColumn(
            name: "Text",
            table: "ButtonActions");
    }
}
