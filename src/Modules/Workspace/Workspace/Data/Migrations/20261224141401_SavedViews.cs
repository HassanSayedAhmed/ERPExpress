using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Workspace.Data.Migrations
{
    /// <inheritdoc />
    public partial class SavedViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ui");

            migrationBuilder.CreateTable(
                name: "SavedView",
                schema: "ui",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ListKey = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    OwnerId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsShared = table.Column<bool>(type: "bit", nullable: false),
                    Filters = table.Column<string>(type: "json", nullable: false),
                    Columns = table.Column<string>(type: "json", nullable: true),
                    Sort = table.Column<string>(type: "varchar(101)", unicode: false, maxLength: 101, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedView", x => new { x.TenantId, x.Id });
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedView_TenantId_ListKey_OwnerId_Name",
                schema: "ui",
                table: "SavedView",
                columns: new[] { "TenantId", "ListKey", "OwnerId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedView",
                schema: "ui");
        }
    }
}
