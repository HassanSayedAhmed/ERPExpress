using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Access.Data.Migrations
{
    /// <inheritdoc />
    public partial class SignInCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                schema: "plat",
                table: "User",
                type: "datetime2(3)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SignInCode",
                schema: "plat",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    CodeHash = table.Column<string>(type: "varchar(400)", unicode: false, maxLength: 400, nullable: false),
                    Channel = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Tries = table.Column<int>(type: "int", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignInCode", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_SignInCode_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "plat",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignInCode",
                schema: "plat");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                schema: "plat",
                table: "User");
        }
    }
}
