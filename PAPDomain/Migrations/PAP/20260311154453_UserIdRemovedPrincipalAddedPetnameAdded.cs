using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class UserIdRemovedPrincipalAddedPetnameAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserID",
                schema: "PAP",
                table: "Persons",
                newName: "PrincipalId");

            migrationBuilder.AddColumn<string>(
                name: "Petname",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PrincipalType",
                schema: "PAP",
                table: "Persons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Persons_PrincipalType_PrincipalId",
                schema: "PAP",
                table: "Persons",
                columns: new[] { "PrincipalType", "PrincipalId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Persons_PrincipalType_PrincipalId",
                schema: "PAP",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Petname",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "PrincipalType",
                schema: "PAP",
                table: "Persons");

            migrationBuilder.RenameColumn(
                name: "PrincipalId",
                schema: "PAP",
                table: "Persons",
                newName: "UserID");
        }
    }
}
