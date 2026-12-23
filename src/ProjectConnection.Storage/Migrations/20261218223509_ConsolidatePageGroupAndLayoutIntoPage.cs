using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261218223509_ConsolidatePageGroupAndLayoutIntoPage : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("PRAGMA foreign_keys = OFF;", suppressTransaction: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ProfileId",
            table: "Pages",
            type: "TEXT",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE Pages
            SET ProfileId = (
                SELECT ProfileId
                FROM PageGroups
                WHERE PageGroups.Id = Pages.PageGroupId
            );
            """);

        migrationBuilder.Sql(
            """
            CREATE TABLE ButtonPlacements_new (
                Id TEXT NOT NULL CONSTRAINT PK_ButtonPlacements PRIMARY KEY,
                ButtonId TEXT NOT NULL,
                GeometryId TEXT NOT NULL,
                PageId TEXT NULL,
                CONSTRAINT FK_ButtonPlacements_ButtonGeometries_GeometryId
                    FOREIGN KEY (GeometryId) REFERENCES ButtonGeometries (Id) ON DELETE CASCADE,
                CONSTRAINT FK_ButtonPlacements_Buttons_ButtonId
                    FOREIGN KEY (ButtonId) REFERENCES Buttons (Id) ON DELETE CASCADE,
                CONSTRAINT FK_ButtonPlacements_Pages_PageId
                    FOREIGN KEY (PageId) REFERENCES Pages (Id)
            );

            INSERT INTO ButtonPlacements_new (Id, ButtonId, GeometryId, PageId)
            SELECT
                bp.Id,
                bp.ButtonId,
                bp.GeometryId,
                COALESCE(
                    (
                        SELECT b.PageId
                        FROM Buttons b
                        INNER JOIN Pages p ON p.Id = b.PageId
                        WHERE b.Id = bp.ButtonId
                    ),
                    (
                        SELECT p.Id
                        FROM Pages p
                        WHERE p.LayoutId = bp.LayoutId
                        ORDER BY p.Id
                        LIMIT 1
                    )
                )
            FROM ButtonPlacements bp;

            DROP TABLE ButtonPlacements;
            ALTER TABLE ButtonPlacements_new RENAME TO ButtonPlacements;
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_Pages_Layouts_LayoutId",
            table: "Pages");

        migrationBuilder.DropForeignKey(
            name: "FK_Pages_PageGroups_PageGroupId",
            table: "Pages");

        migrationBuilder.DropIndex(
            name: "IX_Pages_PageGroupId",
            table: "Pages");

        migrationBuilder.DropIndex(
            name: "IX_Pages_LayoutId",
            table: "Pages");

        migrationBuilder.DropColumn(
            name: "PageGroupId",
            table: "Pages");

        migrationBuilder.DropColumn(
            name: "LayoutId",
            table: "Pages");

        migrationBuilder.DropTable(
            name: "PageGroups");

        migrationBuilder.DropTable(
            name: "Layouts");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_ButtonId",
            table: "ButtonPlacements",
            column: "ButtonId");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_GeometryId",
            table: "ButtonPlacements",
            column: "GeometryId");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_PageId",
            table: "ButtonPlacements",
            column: "PageId");

        migrationBuilder.CreateIndex(
            name: "IX_Pages_ProfileId",
            table: "Pages",
            column: "ProfileId");

        migrationBuilder.AddForeignKey(
            name: "FK_Pages_Profiles_ProfileId",
            table: "Pages",
            column: "ProfileId",
            principalTable: "Profiles",
            principalColumn: "Id");

        migrationBuilder.Sql("PRAGMA foreign_keys = ON;", suppressTransaction: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("PRAGMA foreign_keys = OFF;", suppressTransaction: true);

        migrationBuilder.Sql(
            """
            CREATE TABLE Layouts (
                Id TEXT NOT NULL CONSTRAINT PK_Layouts PRIMARY KEY,
                LayoutKind TEXT NOT NULL
            );

            CREATE TABLE PageGroups (
                Id TEXT NOT NULL CONSTRAINT PK_PageGroups PRIMARY KEY,
                ProfileId TEXT NOT NULL,
                DisplayName TEXT NOT NULL,
                "Order" INTEGER NOT NULL,
                CONSTRAINT FK_PageGroups_Profiles_ProfileId
                    FOREIGN KEY (ProfileId) REFERENCES Profiles (Id) ON DELETE CASCADE
            );

            INSERT INTO PageGroups (Id, ProfileId, DisplayName, "Order")
            SELECT Id, ProfileId, Name, 0
            FROM Pages
            WHERE ProfileId IS NOT NULL;

            INSERT INTO Layouts (Id, LayoutKind)
            SELECT Id, ''
            FROM Pages;

            INSERT OR IGNORE INTO Layouts (Id, LayoutKind)
            SELECT '00000000-0000-0000-0000-000000000000', ''
            WHERE EXISTS (SELECT 1 FROM ButtonPlacements WHERE PageId IS NULL);

            CREATE TABLE Pages_new (
                Id TEXT NOT NULL CONSTRAINT PK_Pages PRIMARY KEY,
                PageGroupId TEXT NOT NULL,
                Name TEXT NOT NULL,
                LayoutId TEXT NULL,
                CONSTRAINT FK_Pages_Layouts_LayoutId
                    FOREIGN KEY (LayoutId) REFERENCES Layouts (Id),
                CONSTRAINT FK_Pages_PageGroups_PageGroupId
                    FOREIGN KEY (PageGroupId) REFERENCES PageGroups (Id) ON DELETE CASCADE
            );

            INSERT INTO Pages_new (Id, PageGroupId, Name, LayoutId)
            SELECT
                Id,
                CASE WHEN ProfileId IS NULL THEN '00000000-0000-0000-0000-000000000000' ELSE Id END,
                Name,
                Id
            FROM Pages;

            DROP TABLE Pages;
            ALTER TABLE Pages_new RENAME TO Pages;

            CREATE TABLE ButtonPlacements_new (
                Id TEXT NOT NULL CONSTRAINT PK_ButtonPlacements PRIMARY KEY,
                LayoutId TEXT NOT NULL,
                ButtonId TEXT NOT NULL,
                GeometryId TEXT NOT NULL,
                CONSTRAINT FK_ButtonPlacements_Layouts_LayoutId
                    FOREIGN KEY (LayoutId) REFERENCES Layouts (Id) ON DELETE CASCADE,
                CONSTRAINT FK_ButtonPlacements_Buttons_ButtonId
                    FOREIGN KEY (ButtonId) REFERENCES Buttons (Id) ON DELETE CASCADE,
                CONSTRAINT FK_ButtonPlacements_ButtonGeometries_GeometryId
                    FOREIGN KEY (GeometryId) REFERENCES ButtonGeometries (Id) ON DELETE CASCADE
            );

            INSERT INTO ButtonPlacements_new (Id, LayoutId, ButtonId, GeometryId)
            SELECT
                Id,
                COALESCE(PageId, '00000000-0000-0000-0000-000000000000'),
                ButtonId,
                GeometryId
            FROM ButtonPlacements;

            DROP TABLE ButtonPlacements;
            ALTER TABLE ButtonPlacements_new RENAME TO ButtonPlacements;

            CREATE INDEX IX_PageGroups_ProfileId ON PageGroups (ProfileId);
            CREATE INDEX IX_Pages_PageGroupId ON Pages (PageGroupId);
            CREATE INDEX IX_Pages_LayoutId ON Pages (LayoutId);
            CREATE INDEX IX_ButtonPlacements_LayoutId ON ButtonPlacements (LayoutId);
            CREATE INDEX IX_ButtonPlacements_ButtonId ON ButtonPlacements (ButtonId);
            CREATE INDEX IX_ButtonPlacements_GeometryId ON ButtonPlacements (GeometryId);
            """);

        migrationBuilder.Sql("PRAGMA foreign_keys = ON;", suppressTransaction: true);
    }
}
