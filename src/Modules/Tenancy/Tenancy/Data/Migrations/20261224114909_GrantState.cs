using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Erp.Tenancy.Data.Migrations
{
    /// <inheritdoc />
    public partial class GrantState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "plat",
                table: "AccessGrant",
                type: "varchar(40)",
                unicode: false,
                maxLength: 40,
                nullable: false,
                defaultValue: "WaitingOwner");

            // Nobody asked the owner about the grants from before this column, so those that need the owner wait for the answer.
            migrationBuilder.Sql(
                "update plat.AccessGrant set State = case when EndedAt is not null then 'Ended' when Kind = 'Implementer' and Area = 'Production' then 'WaitingOwner' else 'Active' end");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AccessGrant_Ended",
                schema: "plat",
                table: "AccessGrant",
                sql: "([State] = 'Ended' and [EndedAt] is not null) or ([State] <> 'Ended' and [EndedAt] is null)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_AccessGrant_Ended",
                schema: "plat",
                table: "AccessGrant");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "plat",
                table: "AccessGrant");
        }
    }
}
