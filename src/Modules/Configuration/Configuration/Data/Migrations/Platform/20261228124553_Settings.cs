using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Configuration.Data.Migrations.Platform
{
    /// <inheritdoc />
    public partial class Settings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "plat");

            migrationBuilder.CreateTable(
                name: "ChangeBatch",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ActorId = table.Column<long>(type: "bigint", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    Items = table.Column<string>(type: "json", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeBatch", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfigVersion",
                schema: "plat",
                columns: table => new
                {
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
                    table.PrimaryKey("PK_ConfigVersion", x => x.Scope);
                });

            migrationBuilder.CreateTable(
                name: "Market",
                schema: "plat",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CountryCode = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    Currency = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: false),
                    PhoneFormat = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    AddressModel = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    TimeZone = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    Languages = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Market", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "SettingDefinition",
                schema: "plat",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    CatalogueId = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Module = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EffectAr = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EffectEn = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ExampleAr = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ExampleEn = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ValueSchema = table.Column<string>(type: "json", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: true),
                    Range = table.Column<string>(type: "json", nullable: false),
                    MostGeneralLevel = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    MostSpecificLevel = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    AllowsLegalEntity = table.Column<bool>(type: "bit", nullable: false),
                    RecordTypes = table.Column<string>(type: "json", nullable: false),
                    ChangeRule = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ChangeableBy = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ClosedStyle = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    DependsOn = table.Column<string>(type: "json", nullable: false),
                    ForScreens = table.Column<bool>(type: "bit", nullable: false),
                    Origin = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingDefinition", x => x.Key);
                    table.CheckConstraint("CK_SettingDefinition_Default", "[DefaultValue] is not null or [Status] = 'Draft'");
                    table.CheckConstraint("CK_SettingDefinition_IsJson", "[DefaultValue] is null or isjson([DefaultValue], value) = 1");
                });

            migrationBuilder.CreateTable(
                name: "ChangeBatchLine",
                schema: "plat",
                columns: table => new
                {
                    BatchId = table.Column<long>(type: "bigint", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Failure = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeBatchLine", x => new { x.BatchId, x.TenantId });
                    table.ForeignKey(
                        name: "FK_ChangeBatchLine_ChangeBatch_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "plat",
                        principalTable: "ChangeBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingChange",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BatchId = table.Column<long>(type: "bigint", nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SettingChange", x => x.Id);
                    table.CheckConstraint("CK_SettingChange_Approver", "[ApprovedBy] is null or [ActorId] is null or [ApprovedBy] <> [ActorId]");
                    table.ForeignKey(
                        name: "FK_SettingChange_ChangeBatch_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "plat",
                        principalTable: "ChangeBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingSet",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MarketCode = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    Status = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CopiedFromId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SettingSet_Market_MarketCode",
                        column: x => x.MarketCode,
                        principalSchema: "plat",
                        principalTable: "Market",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SettingSet_SettingSet_CopiedFromId",
                        column: x => x.CopiedFromId,
                        principalSchema: "plat",
                        principalTable: "SettingSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeatureDefinition",
                schema: "plat",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    ParentKey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Module = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Level = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    SwitchKey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Needs = table.Column<string>(type: "json", nullable: false),
                    IsProtected = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureDefinition", x => x.Key);
                    table.CheckConstraint("CK_FeatureDefinition_Protected", "[IsProtected] = 0 or [SwitchKey] is null");
                    table.ForeignKey(
                        name: "FK_FeatureDefinition_FeatureDefinition_ParentKey",
                        column: x => x.ParentKey,
                        principalSchema: "plat",
                        principalTable: "FeatureDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeatureDefinition_SettingDefinition_SwitchKey",
                        column: x => x.SwitchKey,
                        principalSchema: "plat",
                        principalTable: "SettingDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OptionList",
                schema: "plat",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    ItemSchema = table.Column<string>(type: "json", nullable: false),
                    MustHaveActive = table.Column<bool>(type: "bit", nullable: false),
                    AllowsAdding = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionList", x => x.Key);
                    table.ForeignKey(
                        name: "FK_OptionList_SettingDefinition_Key",
                        column: x => x.Key,
                        principalSchema: "plat",
                        principalTable: "SettingDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingPolicy",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Level = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ScopeId = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ChangeableBy = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    VisibleToCompany = table.Column<bool>(type: "bit", nullable: true),
                    Range = table.Column<string>(type: "json", nullable: true),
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
                    table.PrimaryKey("PK_SettingPolicy", x => x.Id);
                    table.CheckConstraint("CK_SettingPolicy_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.ForeignKey(
                        name: "FK_SettingPolicy_SettingDefinition_Key",
                        column: x => x.Key,
                        principalSchema: "plat",
                        principalTable: "SettingDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingValue",
                schema: "plat",
                columns: table => new
                {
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
                    table.PrimaryKey("PK_SettingValue", x => x.Id);
                    table.CheckConstraint("CK_SettingValue_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.CheckConstraint("CK_SettingValue_Level", "[Level] in ('Platform', 'Market')");
                    table.CheckConstraint("CK_SettingValue_Lock", "[IsInherit] = 0 or [IsLocked] = 0");
                    table.CheckConstraint("CK_SettingValue_Value", "([IsInherit] = 1 and [Value] is null) or ([IsInherit] = 0 and [Value] is not null and isjson([Value], value) = 1)");
                    table.ForeignKey(
                        name: "FK_SettingValue_SettingDefinition_Key",
                        column: x => x.Key,
                        principalSchema: "plat",
                        principalTable: "SettingDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingSetVersion",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SetId = table.Column<long>(type: "bigint", nullable: false),
                    VersionNo = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    StartsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    EndsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    EndAction = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    SupportLevel = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    StarterPackageId = table.Column<long>(type: "bigint", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    ChangeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingSetVersion", x => x.Id);
                    table.CheckConstraint("CK_SettingSetVersion_Dates", "[EndsOn] is null or [StartsOn] is null or [EndsOn] >= [StartsOn]");
                    table.CheckConstraint("CK_SettingSetVersion_Published", "[Status] <> 'Published' or [PublishedAt] is not null");
                    table.ForeignKey(
                        name: "FK_SettingSetVersion_SettingSet_SetId",
                        column: x => x.SetId,
                        principalSchema: "plat",
                        principalTable: "SettingSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OptionItem",
                schema: "plat",
                columns: table => new
                {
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
                    table.PrimaryKey("PK_OptionItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptionItem_OptionList_ListKey",
                        column: x => x.ListKey,
                        principalSchema: "plat",
                        principalTable: "OptionList",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SettingSetValue",
                schema: "plat",
                columns: table => new
                {
                    VersionId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", maxLength: -1, nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingSetValue", x => new { x.VersionId, x.Key });
                    table.CheckConstraint("CK_SettingSetValue_Value", "isjson([Value], value) = 1");
                    table.ForeignKey(
                        name: "FK_SettingSetValue_SettingDefinition_Key",
                        column: x => x.Key,
                        principalSchema: "plat",
                        principalTable: "SettingDefinition",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SettingSetValue_SettingSetVersion_VersionId",
                        column: x => x.VersionId,
                        principalSchema: "plat",
                        principalTable: "SettingSetVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TenantSettingSet",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    VersionId = table.Column<long>(type: "bigint", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    IsFirst = table.Column<bool>(type: "bit", nullable: false),
                    ContractStart = table.Column<DateOnly>(type: "date", nullable: true),
                    ContractEnd = table.Column<DateOnly>(type: "date", nullable: true),
                    EndAction = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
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
                    table.PrimaryKey("PK_TenantSettingSet", x => x.Id);
                    table.CheckConstraint("CK_TenantSettingSet_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.CheckConstraint("CK_TenantSettingSet_Dates", "[ContractEnd] is null or [ContractStart] is null or [ContractEnd] >= [ContractStart]");
                    table.CheckConstraint("CK_TenantSettingSet_First", "[IsFirst] = 0 or [CancelledAt] is null");
                    table.ForeignKey(
                        name: "FK_TenantSettingSet_SettingSetVersion_VersionId",
                        column: x => x.VersionId,
                        principalSchema: "plat",
                        principalTable: "SettingSetVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OptionState",
                schema: "plat",
                columns: table => new
                {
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
                    table.PrimaryKey("PK_OptionState", x => x.Id);
                    table.CheckConstraint("CK_OptionState_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
                    table.ForeignKey(
                        name: "FK_OptionState_OptionItem_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "plat",
                        principalTable: "OptionItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeatureDefinition_ParentKey",
                schema: "plat",
                table: "FeatureDefinition",
                column: "ParentKey");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureDefinition_SwitchKey",
                schema: "plat",
                table: "FeatureDefinition",
                column: "SwitchKey");

            migrationBuilder.CreateIndex(
                name: "IX_OptionItem_ListKey_Level_ScopeId_Code",
                schema: "plat",
                table: "OptionItem",
                columns: new[] { "ListKey", "Level", "ScopeId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OptionState_ItemId_Level_ScopeId_EffectiveFrom_Id",
                schema: "plat",
                table: "OptionState",
                columns: new[] { "ItemId", "Level", "ScopeId", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingChange_BatchId",
                schema: "plat",
                table: "SettingChange",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingChange_State_EffectiveFrom",
                schema: "plat",
                table: "SettingChange",
                columns: new[] { "State", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingChange_TenantId_Id",
                schema: "plat",
                table: "SettingChange",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingDefinition_CatalogueId",
                schema: "plat",
                table: "SettingDefinition",
                column: "CatalogueId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingPolicy_Key_Level_ScopeId_EffectiveFrom_Id",
                schema: "plat",
                table: "SettingPolicy",
                columns: new[] { "Key", "Level", "ScopeId", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SettingSet_CopiedFromId",
                schema: "plat",
                table: "SettingSet",
                column: "CopiedFromId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingSet_MarketCode",
                schema: "plat",
                table: "SettingSet",
                column: "MarketCode");

            migrationBuilder.CreateIndex(
                name: "IX_SettingSetValue_Key",
                schema: "plat",
                table: "SettingSetValue",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_SettingSetVersion_SetId_VersionNo",
                schema: "plat",
                table: "SettingSetVersion",
                columns: new[] { "SetId", "VersionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SettingValue_Key_Level_ScopeId_EffectiveFrom_Id",
                schema: "plat",
                table: "SettingValue",
                columns: new[] { "Key", "Level", "ScopeId", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantSettingSet_TenantId_Kind_EffectiveFrom_Id",
                schema: "plat",
                table: "TenantSettingSet",
                columns: new[] { "TenantId", "Kind", "EffectiveFrom", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantSettingSet_VersionId",
                schema: "plat",
                table: "TenantSettingSet",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "UX_TenantSettingSet_OneFirst",
                schema: "plat",
                table: "TenantSettingSet",
                columns: new[] { "TenantId", "Kind" },
                unique: true,
                filter: "[IsFirst] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChangeBatchLine",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "ConfigVersion",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "FeatureDefinition",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "OptionState",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingChange",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingPolicy",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingSetValue",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingValue",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "TenantSettingSet",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "OptionItem",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "ChangeBatch",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingSetVersion",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "OptionList",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingSet",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "SettingDefinition",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "Market",
                schema: "plat");
        }
    }
}
