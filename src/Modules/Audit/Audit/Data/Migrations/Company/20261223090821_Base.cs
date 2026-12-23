using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Audit.Data.Migrations.Company
{
    /// <inheritdoc />
    public partial class Base : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "aud");

            migrationBuilder.CreateTable(
                name: "AuditEntry",
                schema: "aud",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    At = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ActorId = table.Column<long>(type: "bigint", nullable: true),
                    ActorKind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    OnBehalfOf = table.Column<long>(type: "bigint", nullable: true),
                    AccessGrantId = table.Column<long>(type: "bigint", nullable: true),
                    Action = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    RecordKind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    RecordId = table.Column<long>(type: "bigint", nullable: true),
                    RecordLabel = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Changes = table.Column<string>(type: "json", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Ip = table.Column<string>(type: "varchar(45)", unicode: false, maxLength: 45, nullable: true),
                    RequestId = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    LegalEntityId = table.Column<long>(type: "bigint", nullable: true),
                    BranchId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEntry", x => new { x.TenantId, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "AuditSeal",
                schema: "aud",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<DateOnly>(type: "date", nullable: false),
                    Lines = table.Column<int>(type: "int", nullable: false),
                    Hash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    CopiedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditSeal", x => new { x.TenantId, x.Day });
                });

            migrationBuilder.CreateTable(
                name: "RecordHistory",
                schema: "aud",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    RecordKind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    AuditEntryId = table.Column<long>(type: "bigint", nullable: false),
                    Field = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordHistory", x => new { x.TenantId, x.Id });
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntry_TenantId_At",
                schema: "aud",
                table: "AuditEntry",
                columns: new[] { "TenantId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntry_TenantId_RecordKind_RecordId_Id",
                schema: "aud",
                table: "AuditEntry",
                columns: new[] { "TenantId", "RecordKind", "RecordId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistory_TenantId_RecordKind_RecordId",
                schema: "aud",
                table: "RecordHistory",
                columns: new[] { "TenantId", "RecordKind", "RecordId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditEntry",
                schema: "aud");

            migrationBuilder.DropTable(
                name: "AuditSeal",
                schema: "aud");

            migrationBuilder.DropTable(
                name: "RecordHistory",
                schema: "aud");
        }
    }
}
