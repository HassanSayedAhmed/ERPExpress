using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Platform.Events.Migrations
{
    /// <inheritdoc />
    public partial class Base : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "evt");

            migrationBuilder.CreateTable(
                name: "BusinessEvent",
                schema: "evt",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    RecordKind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    At = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ActorId = table.Column<long>(type: "bigint", nullable: true),
                    LegalEntityId = table.Column<long>(type: "bigint", nullable: true),
                    BranchId = table.Column<long>(type: "bigint", nullable: true),
                    StorefrontId = table.Column<long>(type: "bigint", nullable: true),
                    IsMoney = table.Column<bool>(type: "bit", nullable: false),
                    Data = table.Column<string>(type: "json", nullable: false),
                    ConfigAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessEvent", x => new { x.TenantId, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "IdempotentCall",
                schema: "evt",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    RequestHash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdempotentCall", x => new { x.TenantId, x.Key });
                });

            migrationBuilder.CreateTable(
                name: "EventDelivery",
                schema: "evt",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<long>(type: "bigint", nullable: false),
                    Listener = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    RecordKind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Tries = table.Column<int>(type: "int", nullable: false),
                    NextTryAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    Error = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventDelivery", x => new { x.TenantId, x.EventId, x.Listener });
                    table.ForeignKey(
                        name: "FK_EventDelivery_BusinessEvent_TenantId_EventId",
                        columns: x => new { x.TenantId, x.EventId },
                        principalSchema: "evt",
                        principalTable: "BusinessEvent",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessEvent_TenantId_RecordKind_RecordId_Id",
                schema: "evt",
                table: "BusinessEvent",
                columns: new[] { "TenantId", "RecordKind", "RecordId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessEvent_TenantId_Type_Id",
                schema: "evt",
                table: "BusinessEvent",
                columns: new[] { "TenantId", "Type", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EventDelivery_TenantId_Listener_RecordKind_RecordId_EventId",
                schema: "evt",
                table: "EventDelivery",
                columns: new[] { "TenantId", "Listener", "RecordKind", "RecordId", "EventId" },
                filter: "[State] <> 'Done'");

            migrationBuilder.CreateIndex(
                name: "IX_IdempotentCall_TenantId_CreatedAt",
                schema: "evt",
                table: "IdempotentCall",
                columns: new[] { "TenantId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventDelivery",
                schema: "evt");

            migrationBuilder.DropTable(
                name: "IdempotentCall",
                schema: "evt");

            migrationBuilder.DropTable(
                name: "BusinessEvent",
                schema: "evt");
        }
    }
}
