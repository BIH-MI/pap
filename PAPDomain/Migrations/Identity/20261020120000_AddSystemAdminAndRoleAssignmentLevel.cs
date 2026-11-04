using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class AddSystemAdminAndRoleAssignmentLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystemAdmin",
                schema: "PAP",
                table: "User",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // existing roles start restrictive: only tenant and system administrators may assign them
            migrationBuilder.AddColumn<byte>(
                name: "AssignmentLevel",
                schema: "PAP",
                table: "Role",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)2);

            // process roles (requester, coordinator, committee member) are recognised by their permissions,
            // not by name; roles that can assign all user roles stay administrative
            migrationBuilder.Sql("""
                UPDATE "PAP"."Role" r
                SET "AssignmentLevel" = 1
                WHERE EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" rc
                        WHERE rc."RoleId" = r."Id"
                          AND rc."ClaimType" = 'Permission'
                          AND rc."ClaimValue" IN ('Permission.Requests.Create', 'Permission.Status.UpdateAll', 'Permission.Votes.Create'))
                  AND NOT EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" rc
                        WHERE rc."RoleId" = r."Id"
                          AND rc."ClaimType" = 'Permission'
                          AND rc."ClaimValue" = 'Permission.UserRoles.UpdateAll');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystemAdmin",
                schema: "PAP",
                table: "User");

            migrationBuilder.DropColumn(
                name: "AssignmentLevel",
                schema: "PAP",
                table: "Role");
        }
    }
}
