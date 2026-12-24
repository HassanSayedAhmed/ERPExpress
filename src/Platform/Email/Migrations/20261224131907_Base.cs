using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Platform.Email.Migrations
{
    /// <inheritdoc />
    public partial class Base : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "plat");

            migrationBuilder.CreateTable(
                name: "EmailMessage",
                schema: "plat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Kind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    Content = table.Column<string>(type: "varchar(max)", unicode: false, maxLength: -1, nullable: true),
                    State = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    Tries = table.Column<int>(type: "int", nullable: false),
                    NextTryAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    UseBefore = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    Error = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    ChangedBy = table.Column<long>(type: "bigint", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailMessage", x => x.Id);
                    table.CheckConstraint("CK_EmailMessage_Content", "([State] = 'Waiting' and [Content] is not null) or ([State] <> 'Waiting' and [Content] is null)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailMessage_NextTryAt",
                schema: "plat",
                table: "EmailMessage",
                column: "NextTryAt",
                filter: "[State] = 'Waiting'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailMessage",
                schema: "plat");
        }
    }
}
