using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Configuration.Data.Migrations.Company
{
    /// <inheritdoc />
    public partial class Settings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "cfg");

            migrationBuilder.CreateTable(
                name: "ConfigVersion",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Scope = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigVersion", x => new { x.TenantId, x.Scope });
                });

            migrationBuilder.CreateTable(
                name: "OptionItem",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ListKey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Level = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ScopeId = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Code = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fields = table.Column<string>(type: "json", nullable: false),
                    IsBuiltIn = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByChangeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionItem", x => new { x.TenantId, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "OptionState",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<long>(type: "bigint", nullable: false),
                    Level = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ScopeId = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    ChangeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionState", x => new { x.TenantId, x.Id });
                    table.CheckConstraint("CK_OptionState_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                });

            migrationBuilder.CreateTable(
                name: "RecordSettingValue",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    RecordType = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true),
                    IsInherit = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    ChangeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordSettingValue", x => new { x.TenantId, x.Id });
                    table.CheckConstraint("CK_RecordSettingValue_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.CheckConstraint("CK_RecordSettingValue_Value", "([IsInherit] = 1 and [Value] is null) or ([IsInherit] = 0 and [Value] is not null and isjson([Value], value) = 1)");
                });

            migrationBuilder.CreateTable(
                name: "SettingChange",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BatchId = table.Column<long>(type: "bigint", nullable: true),
                    ActorId = table.Column<long>(type: "bigint", nullable: true),
                    ActorKind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    Items = table.Column<string>(type: "json", nullable: false),
                    Effect = table.Column<string>(type: "json", nullable: true),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ApprovalRequestId = table.Column<long>(type: "bigint", nullable: true),
                    ApprovedBy = table.Column<long>(type: "bigint", nullable: true),
                    RestoresChangeId = table.Column<long>(type: "bigint", nullable: true),
                    RestoresDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingChange", x => new { x.TenantId, x.Id });
                    table.CheckConstraint("CK_SettingChange_Approver", "[ApprovedBy] is null or [ActorId] is null or [ApprovedBy] <> [ActorId]");
                });

            migrationBuilder.CreateTable(
                name: "SettingValue",
                schema: "cfg",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Level = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ScopeId = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true),
                    IsInherit = table.Column<bool>(type: "bit", nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    IsRangeException = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    ChangeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingValue", x => new { x.TenantId, x.Id });
                    table.CheckConstraint("CK_SettingValue_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.CheckConstraint("CK_SettingValue_Level", "[Level] in ('Company', 'LegalEntity', 'Branch')");
                    table.CheckConstraint("CK_SettingValue_Lock", "[IsInherit] = 0 or [IsLocked] = 0");
                    table.CheckConstraint("CK_SettingValue_Value", "([IsInherit] = 1 and [Value] is null) or ([IsInherit] = 0 and [Value] is not null and isjson([Value], value) = 1)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_OptionItem_TenantId_ListKey_Level_ScopeId_Code",
                schema: "cfg",
                table: "OptionItem",
                columns: new[] { "TenantId", "ListKey", "Level", "ScopeId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OptionState_TenantId_ItemId_Level_ScopeId_EffectiveFrom_Id",
                schema: "cfg",
                table: "OptionState",
                columns: new[] { "TenantId", "ItemId", "Level", "ScopeId", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_RecordSettingValue_TenantId_Key_RecordType_RecordId_EffectiveFrom_Id",
                schema: "cfg",
                table: "RecordSettingValue",
                columns: new[] { "TenantId", "Key", "RecordType", "RecordId", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingChange_TenantId_State_EffectiveFrom",
                schema: "cfg",
                table: "SettingChange",
                columns: new[] { "TenantId", "State", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingValue_TenantId_Key_Level_ScopeId_EffectiveFrom_Id",
                schema: "cfg",
                table: "SettingValue",
                columns: new[] { "TenantId", "Key", "Level", "ScopeId", "EffectiveFrom", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfigVersion",
                schema: "cfg");

            migrationBuilder.DropTable(
                name: "OptionItem",
                schema: "cfg");

            migrationBuilder.DropTable(
                name: "OptionState",
                schema: "cfg");

            migrationBuilder.DropTable(
                name: "RecordSettingValue",
                schema: "cfg");

            migrationBuilder.DropTable(
                name: "SettingChange",
                schema: "cfg");

            migrationBuilder.DropTable(
                name: "SettingValue",
                schema: "cfg");
        }
    }
}
