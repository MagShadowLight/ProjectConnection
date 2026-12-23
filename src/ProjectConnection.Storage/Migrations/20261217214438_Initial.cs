using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectConnection.Storage.Migrations;

/// <inheritdoc />
public partial class _20261217214438_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ButtonAppearances",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                BackgroundColor = table.Column<string>(type: "TEXT", nullable: true),
                ForegroundColor = table.Column<string>(type: "TEXT", nullable: true),
                BorderColor = table.Column<string>(type: "TEXT", nullable: true),
                BorderThickness = table.Column<double>(type: "REAL", nullable: true),
                CornerRadius = table.Column<double>(type: "REAL", nullable: true),
                FontSize = table.Column<double>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ButtonAppearances", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ButtonGeometries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Left = table.Column<double>(type: "REAL", nullable: false),
                Top = table.Column<double>(type: "REAL", nullable: false),
                Width = table.Column<double>(type: "REAL", nullable: false),
                Height = table.Column<double>(type: "REAL", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ButtonGeometries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DraftRecoveryMetadata",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DraftRecoveryMetadata", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Layouts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                LayoutKind = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Layouts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PhotoReferences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                FilePath = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PhotoReferences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ProfileSettings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RecordReferences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                RecordType = table.Column<string>(type: "TEXT", nullable: false),
                RecordId = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecordReferences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EditDrafts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TargetId = table.Column<Guid>(type: "TEXT", nullable: false),
                RecoveryMetadataId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EditDrafts", x => x.Id);
                table.ForeignKey(
                    name: "FK_EditDrafts_DraftRecoveryMetadata_RecoveryMetadataId",
                    column: x => x.RecoveryMetadataId,
                    principalTable: "DraftRecoveryMetadata",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EditDrafts_RecordReferences_TargetId",
                    column: x => x.TargetId,
                    principalTable: "RecordReferences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VersionedEdits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                EditDraftId = table.Column<Guid>(type: "TEXT", nullable: false),
                Version = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VersionedEdits", x => x.Id);
                table.ForeignKey(
                    name: "FK_VersionedEdits_EditDrafts_EditDraftId",
                    column: x => x.EditDraftId,
                    principalTable: "EditDrafts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ButtonActions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ButtonId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ButtonActions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ButtonPlacements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                LayoutId = table.Column<Guid>(type: "TEXT", nullable: false),
                ButtonId = table.Column<Guid>(type: "TEXT", nullable: false),
                GeometryId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ButtonPlacements", x => x.Id);
                table.ForeignKey(
                    name: "FK_ButtonPlacements_ButtonGeometries_GeometryId",
                    column: x => x.GeometryId,
                    principalTable: "ButtonGeometries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ButtonPlacements_Layouts_LayoutId",
                    column: x => x.LayoutId,
                    principalTable: "Layouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Buttons",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Label = table.Column<string>(type: "TEXT", nullable: false),
                AppearanceId = table.Column<Guid>(type: "TEXT", nullable: true),
                PhotoId = table.Column<Guid>(type: "TEXT", nullable: true),
                PageId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Buttons", x => x.Id);
                table.ForeignKey(
                    name: "FK_Buttons_ButtonAppearances_AppearanceId",
                    column: x => x.AppearanceId,
                    principalTable: "ButtonAppearances",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Buttons_PhotoReferences_PhotoId",
                    column: x => x.PhotoId,
                    principalTable: "PhotoReferences",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "PageGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ProfileId = table.Column<Guid>(type: "TEXT", nullable: false),
                DisplayName = table.Column<string>(type: "TEXT", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PageGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Pages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                PageGroupId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                LayoutId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pages_Layouts_LayoutId",
                    column: x => x.LayoutId,
                    principalTable: "Layouts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Pages_PageGroups_PageGroupId",
                    column: x => x.PageGroupId,
                    principalTable: "PageGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SettingsId = table.Column<Guid>(type: "TEXT", nullable: false),
                HomePageId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_Profiles_Pages_HomePageId",
                    column: x => x.HomePageId,
                    principalTable: "Pages",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Profiles_ProfileSettings_SettingsId",
                    column: x => x.SettingsId,
                    principalTable: "ProfileSettings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ButtonActions_ButtonId",
            table: "ButtonActions",
            column: "ButtonId");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_ButtonId",
            table: "ButtonPlacements",
            column: "ButtonId");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_GeometryId",
            table: "ButtonPlacements",
            column: "GeometryId");

        migrationBuilder.CreateIndex(
            name: "IX_ButtonPlacements_LayoutId",
            table: "ButtonPlacements",
            column: "LayoutId");

        migrationBuilder.CreateIndex(
            name: "IX_Buttons_AppearanceId",
            table: "Buttons",
            column: "AppearanceId");

        migrationBuilder.CreateIndex(
            name: "IX_Buttons_PageId",
            table: "Buttons",
            column: "PageId");

        migrationBuilder.CreateIndex(
            name: "IX_Buttons_PhotoId",
            table: "Buttons",
            column: "PhotoId");

        migrationBuilder.CreateIndex(
            name: "IX_EditDrafts_RecoveryMetadataId",
            table: "EditDrafts",
            column: "RecoveryMetadataId");

        migrationBuilder.CreateIndex(
            name: "IX_EditDrafts_TargetId",
            table: "EditDrafts",
            column: "TargetId");

        migrationBuilder.CreateIndex(
            name: "IX_PageGroups_ProfileId",
            table: "PageGroups",
            column: "ProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_Pages_LayoutId",
            table: "Pages",
            column: "LayoutId");

        migrationBuilder.CreateIndex(
            name: "IX_Pages_PageGroupId",
            table: "Pages",
            column: "PageGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_HomePageId",
            table: "Profiles",
            column: "HomePageId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_SettingsId",
            table: "Profiles",
            column: "SettingsId");

        migrationBuilder.CreateIndex(
            name: "IX_VersionedEdits_EditDraftId",
            table: "VersionedEdits",
            column: "EditDraftId");

        migrationBuilder.AddForeignKey(
            name: "FK_ButtonActions_Buttons_ButtonId",
            table: "ButtonActions",
            column: "ButtonId",
            principalTable: "Buttons",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ButtonPlacements_Buttons_ButtonId",
            table: "ButtonPlacements",
            column: "ButtonId",
            principalTable: "Buttons",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Buttons_Pages_PageId",
            table: "Buttons",
            column: "PageId",
            principalTable: "Pages",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_PageGroups_Profiles_ProfileId",
            table: "PageGroups",
            column: "ProfileId",
            principalTable: "Profiles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Pages_Layouts_LayoutId",
            table: "Pages");

        migrationBuilder.DropForeignKey(
            name: "FK_Profiles_Pages_HomePageId",
            table: "Profiles");

        migrationBuilder.DropTable(
            name: "ButtonActions");

        migrationBuilder.DropTable(
            name: "ButtonPlacements");

        migrationBuilder.DropTable(
            name: "VersionedEdits");

        migrationBuilder.DropTable(
            name: "ButtonGeometries");

        migrationBuilder.DropTable(
            name: "Buttons");

        migrationBuilder.DropTable(
            name: "EditDrafts");

        migrationBuilder.DropTable(
            name: "ButtonAppearances");

        migrationBuilder.DropTable(
            name: "PhotoReferences");

        migrationBuilder.DropTable(
            name: "DraftRecoveryMetadata");

        migrationBuilder.DropTable(
            name: "RecordReferences");

        migrationBuilder.DropTable(
            name: "Layouts");

        migrationBuilder.DropTable(
            name: "Pages");

        migrationBuilder.DropTable(
            name: "PageGroups");

        migrationBuilder.DropTable(
            name: "Profiles");

        migrationBuilder.DropTable(
            name: "ProfileSettings");
    }
}
