using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Tenancy.Data.Migrations
{
    /// <inheritdoc />
    public partial class Base : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "plat");

            migrationBuilder.CreateSequence<int>(
                name: "TenantNumbers",
                schema: "plat");

            migrationBuilder.CreateTable(
                name: "DataStore",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    SizeLimit = table.Column<long>(type: "bigint", nullable: true),
                    LastBackupAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataStore", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Partner",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContactPhone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContactEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partner", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tenant",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Environment = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    SandboxOfTenantId = table.Column<int>(type: "int", nullable: true),
                    MarketCode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Country = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    BaseCurrency = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: false),
                    OtherCurrencies = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    TimeZone = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    DefaultLanguage = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    TaxRegion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    FiscalYearStart = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Status = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    StatusReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StatusBy = table.Column<long>(type: "bigint", nullable: true),
                    OwnerUserId = table.Column<long>(type: "bigint", nullable: true),
                    GoLiveOn = table.Column<DateOnly>(type: "date", nullable: true),
                    DataStoreId = table.Column<long>(type: "bigint", nullable: false),
                    SchemaVersion = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    ProvisioningStep = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenant", x => x.Id);
                    table.CheckConstraint("CK_Tenant_Code", "[Code] not like '%[^a-z0-9-]%'");
                    table.CheckConstraint("CK_Tenant_Sandbox", "([Environment] = 'Sandbox' and [SandboxOfTenantId] is not null) or ([Environment] = 'Production' and [SandboxOfTenantId] is null)");
                    table.ForeignKey(
                        name: "FK_Tenant_DataStore_DataStoreId",
                        column: x => x.DataStoreId,
                        principalSchema: "plat",
                        principalTable: "DataStore",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tenant_Tenant_SandboxOfTenantId",
                        column: x => x.SandboxOfTenantId,
                        principalSchema: "plat",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Implementer",
                schema: "plat",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PartnerId = table.Column<long>(type: "bigint", nullable: true),
                    Certificates = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Implementer", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Implementer_Partner_PartnerId",
                        column: x => x.PartnerId,
                        principalSchema: "plat",
                        principalTable: "Partner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccessGrant",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Area = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    Modules = table.Column<string>(type: "varchar(400)", unicode: false, maxLength: 400, nullable: true),
                    StartsAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    GrantedBy = table.Column<long>(type: "bigint", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    EndedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessGrant", x => x.Id);
                    table.CheckConstraint("CK_AccessGrant_Time", "[EndsAt] > [StartsAt]");
                    table.ForeignKey(
                        name: "FK_AccessGrant_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "plat",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StorefrontHost",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Host = table.Column<string>(type: "varchar(253)", unicode: false, maxLength: 253, nullable: false),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    StorefrontId = table.Column<long>(type: "bigint", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    LastCheckAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    LastError = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorefrontHost", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StorefrontHost_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "plat",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessGrant_TenantId_EndsAt",
                schema: "plat",
                table: "AccessGrant",
                columns: new[] { "TenantId", "EndsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AccessGrant_UserId_EndsAt",
                schema: "plat",
                table: "AccessGrant",
                columns: new[] { "UserId", "EndsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStore_Name",
                schema: "plat",
                table: "DataStore",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Implementer_PartnerId",
                schema: "plat",
                table: "Implementer",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_StorefrontHost_Host",
                schema: "plat",
                table: "StorefrontHost",
                column: "Host",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StorefrontHost_TenantId",
                schema: "plat",
                table: "StorefrontHost",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_Code",
                schema: "plat",
                table: "Tenant",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_DataStoreId",
                schema: "plat",
                table: "Tenant",
                column: "DataStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_SandboxOfTenantId",
                schema: "plat",
                table: "Tenant",
                column: "SandboxOfTenantId",
                unique: true,
                filter: "[SandboxOfTenantId] is not null");

            migrationBuilder.CreateIndex(
                name: "UX_Tenant_OnePlatform",
                schema: "plat",
                table: "Tenant",
                column: "Kind",
                unique: true,
                filter: "[Kind] = 'Platform'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessGrant",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "Implementer",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "StorefrontHost",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "Partner",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "Tenant",
                schema: "plat");

            migrationBuilder.DropTable(
                name: "DataStore",
                schema: "plat");

            migrationBuilder.DropSequence(
                name: "TenantNumbers",
                schema: "plat");
        }
    }
}
